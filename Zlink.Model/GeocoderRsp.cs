using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model
{
    /// <summary>
    /// 高德地图解析
    /// </summary>

    public class GeocoderRsp
    {
        /// <summary>
        /// 
        /// </summary>
        public int status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string request_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public LocationResult? result { get; set; }
    }
    public class Location
    {
        /// <summary>
        /// 
        /// </summary>
        public decimal lat { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal lng { get; set; }
    }

    public class Formatted_addresses
    {
        /// <summary>
        /// 海淀区中关村中国技术交易大厦(彩和坊路西)
        /// </summary>
        public string recommend { get; set; }
        /// <summary>
        /// 海淀区中关村中国技术交易大厦(彩和坊路西)
        /// </summary>
        public string rough { get; set; }
    }

    public class Address_component
    {
        /// <summary>
        /// 中国
        /// </summary>
        public string nation { get; set; }
        /// <summary>
        /// 北京市
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 北京市
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 海淀区
        /// </summary>
        public string district { get; set; }
        /// <summary>
        /// 北四环西路
        /// </summary>
        public string street { get; set; }
        /// <summary>
        /// 北四环西路66号
        /// </summary>
        public string street_number { get; set; }
    }

    public class Ad_info
    {
        /// <summary>
        /// 
        /// </summary>
        public string nation_code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string adcode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string city_code { get; set; }
        /// <summary>
        /// 中国,北京市,北京市,海淀区
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 中国
        /// </summary>
        public string nation { get; set; }
        /// <summary>
        /// 北京市
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 北京市
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 海淀区
        /// </summary>
        public string district { get; set; }
    }

    public class Business_area
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 中关村
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int _distance { get; set; }
        /// <summary>
        /// 内
        /// </summary>
        public string _dir_desc { get; set; }
    }


    public class Famous_area
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 中关村
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int _distance { get; set; }
        /// <summary>
        /// 内
        /// </summary>
        public string _dir_desc { get; set; }
    }

    public class Crossroad
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 彩和坊路/海淀北一街(路口)
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double _distance { get; set; }
        /// <summary>
        /// 西
        /// </summary>
        public string _dir_desc { get; set; }
    }

    public class Town
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 海淀街道
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int _distance { get; set; }
        /// <summary>
        /// 内
        /// </summary>
        public string _dir_desc { get; set; }
    }

    public class Street_number
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 北四环西路66号
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double _distance { get; set; }
        /// <summary>
        /// 西
        /// </summary>
        public string _dir_desc { get; set; }
    }

    public class Street
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 彩和坊路
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double _distance { get; set; }
        /// <summary>
        /// 西
        /// </summary>
        public string _dir_desc { get; set; }
    }

    public class Landmark_l2
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 中国技术交易大厦
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int _distance { get; set; }
        /// <summary>
        /// 内
        /// </summary>
        public string _dir_desc { get; set; }
    }

    public class Address_reference
    {
        /// <summary>
        /// 
        /// </summary>
        public Business_area business_area { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Famous_area famous_area { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Crossroad crossroad { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Town town { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Street_number street_number { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Street street { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Landmark_l2 landmark_l2 { get; set; }
    }

    public class PoisItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 中国技术交易大厦
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 北京市海淀区北四环西路66号
        /// </summary>
        public string address { get; set; }
        /// <summary>
        /// 房产小区:商务楼宇
        /// </summary>
        public string category { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Ad_info ad_info { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int _distance { get; set; }
        /// <summary>
        /// 内
        /// </summary>
        public string _dir_desc { get; set; }
    }

    public class LocationResult
    {
        /// <summary>
        /// 
        /// </summary>
        public Location location { get; set; }
        /// <summary>
        /// 北京市海淀区北四环西路66号
        /// </summary>
        public string address { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Formatted_addresses formatted_addresses { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Address_component address_component { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Ad_info ad_info { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Address_reference address_reference { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int poi_count { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<PoisItem> pois { get; set; }
    }

}
