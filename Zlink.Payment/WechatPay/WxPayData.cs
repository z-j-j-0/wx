
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Xml;

namespace Zlink.Payment.WechatPay
{
    public class WxPayData
    {
        private SortedDictionary<string, object> m_values = new SortedDictionary<string, object>();
        public const string SIGN_TYPE_MD5 = "MD5";
        public const string SIGN_TYPE_HMAC_SHA256 = "HMAC-SHA256";

        public static void Log(string str)
        {
            string str1 = string.Format("{0}:{1}\n", DateTime.Now, str);
            try
            {
                string str2 = Path.Combine(AppContext.BaseDirectory, "WxPay");
                if (!Directory.Exists(str2))
                    Directory.CreateDirectory(str2);
                string path = Path.Combine(str2, DateTime.Now.ToString("yy-MM-dd") + ".log");
                if (!File.Exists(path))
                {
                    FileStream fileStream = File.Create(path);
                   var d = Encoding.UTF8.GetBytes(str1);
                    fileStream.Write(d,0,d.Length);
                    fileStream.Flush();
                    fileStream.Close();
                    fileStream.Dispose();
                }
                else
                {
                    StreamWriter streamWriter = File.AppendText(path);
                    streamWriter.WriteLine(str1);
                    streamWriter.Flush();
                    streamWriter.Close();
                    streamWriter.Dispose();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        public void SetValue(string key, object value)
        {
            m_values[key] = value;
        }

        public object GetValue(string key)
        {
            object obj = null;
            m_values.TryGetValue(key, out obj);
            return obj;
        }

        public bool IsSet(string key)
        {
            object obj = null;
            m_values.TryGetValue(key, out obj);
            return obj != null;
        }

        public string ToXml()
        {
            if (m_values.Count == 0)
            {
                Log(GetType().ToString() + ":WxPayData数据为空!");
                throw new WxPayException("WxPayData数据为空!");
            }
            string str = "<xml>";
            foreach (KeyValuePair<string, object> mValue in m_values)
            {
                if (mValue.Value == null)
                {
                    Log(GetType().ToString() + ":WxPayData内部含有值为null的字段!");
                    throw new WxPayException("WxPayData内部含有值为null的字段!");
                }
                if (mValue.Value.GetType() == typeof(int))
                    str = str + "<" + mValue.Key + ">" + mValue.Value + "</" + mValue.Key + ">";
                else if (mValue.Value.GetType() == typeof(string))
                {
                    str = str + "<" + mValue.Key + "><![CDATA[" + mValue.Value + "]]></" + mValue.Key + ">";
                }
                else
                {
                    Log(GetType().ToString() + ":WxPayData字段数据类型错误!");
                    throw new WxPayException("WxPayData字段数据类型错误!");
                }
            }
            return str + "</xml>";
        }

        public SortedDictionary<string, object> FromXml(string xml)
        {
            if (string.IsNullOrEmpty(xml))
            {
                Log(GetType().ToString() + ":将空的xml串转换为WxPayData不合法!");
                throw new WxPayException("将空的xml串转换为WxPayData不合法!");
            }
            XmlDocument safeXmlDocument = new XmlDocument();
            safeXmlDocument.LoadXml(xml);
            XmlNodeList nodeList = safeXmlDocument.FirstChild.ChildNodes;
            foreach (XmlNode item in nodeList)
            {
                XmlElement xe = (XmlElement)item;
                m_values[xe.Name] = xe.InnerText;//获取xml的键值对到WxPayData内部的数据中
            }
            return m_values;
        }

        public string ToUrl()
        {
            string str = "";
            foreach (KeyValuePair<string, object> mValue in m_values)
            {
                if (mValue.Value == null)
                {
                    Log(GetType().ToString() + ":WxPayData内部含有值为null的字段!");
                    throw new WxPayException("WxPayData内部含有值为null的字段!");
                }
                if (mValue.Key != "sign" && mValue.Value.ToString() != "")
                    str = str + mValue.Key + "=" + mValue.Value + "&";
            }
            return str.Trim('&');
        }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(m_values);
        }

        public string ToPrintStr()
        {
            string s = "";
            foreach (KeyValuePair<string, object> mValue in m_values)
            {
                if (mValue.Value == null)
                {
                    Log(GetType().ToString() + ":WxPayData内部含有值为null的字段!");
                    throw new WxPayException("WxPayData内部含有值为null的字段!");
                }
                s += string.Format("{0}={1}\n", mValue.Key, mValue.Value.ToString());
            }
            string str = HttpUtility.HtmlEncode(s);
            Log(GetType().ToString() + ":Print in Web Page!$" + str);
            return str;
        }

        public string MakeSign(string signType,string key)
        {
            string plaintext = ToUrl() + "&key=" + key;
            if (signType == SIGN_TYPE_MD5)
            {
                byte[] hash = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(plaintext));
                StringBuilder stringBuilder = new StringBuilder();
                foreach (byte num in hash)
                    stringBuilder.Append(num.ToString("x2"));
                return stringBuilder.ToString().ToUpper();
            }
            if (signType == SIGN_TYPE_HMAC_SHA256)
                return CalcHMACSHA256Hash(plaintext, key);
            throw new WxPayException("sign_type 不合法");
        }

        public bool CheckSign(string signType,string key)
        {
            if (!IsSet("sign"))
            {
                Log(GetType().ToString() + ":WxPayData签名不存在");
                return false;
            }
            if (GetValue("sign") == null || GetValue("sign").ToString() == "")
            {
                Log(GetType().ToString() + ":WxPayData签名存在但不合法!");
                return false;
            }
            string sign = GetValue("sign").ToString();
            if (MakeSign(signType,key).Equals(sign, StringComparison.InvariantCultureIgnoreCase))
                return true;
            Log(GetType().ToString() + ":WxPayData签名验证错误!");
            return false;
        }


        public SortedDictionary<string, object> GetValues()
        {
            return m_values;
        }

        private string CalcHMACSHA256Hash(string plaintext, string salt)
        {
            byte[] bytes =Encoding.Default.GetBytes(plaintext);
            return string.Join("", ((IEnumerable<byte>)new HMACSHA256(Encoding.Default.GetBytes(salt)).ComputeHash(bytes)).ToList().Select(b => b.ToString("x2")).ToArray());
        }
    }
}

