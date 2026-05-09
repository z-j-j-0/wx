
using WalkingTec.Mvvm.Core.Support.Json;
using Zlink.Model;

namespace Zlink.Extensions
{
    public static class ZlinkDCExtension
    {
        /// <summary>
        /// 为查询语句添加关联表的权限过滤
        /// </summary>
        /// <typeparam name="T">源数据类</typeparam>
        /// <param name="baseQuery">源Query</param>
        /// <param name="wtmcontext"></param>
        /// <param name="IdFields">关联表外键,当有多个时，用or 语句连接</param>
        /// <returns>修改后的查询语句</returns>
        public static IQueryable<T> DPWhereOr<T>(this IQueryable<T> baseQuery, WTMContext wtmcontext, params Expression<Func<T, object>>[] IdFields) where T : TopBasePoco
        {
            var ccount = IdFields.Length;
            var dps = wtmcontext?.LoginUserInfo?.DataPrivileges;
            //循环所有关联外键
            List<string> tableName = new List<string>();
            foreach (var IdField in IdFields)
            {

                //将外键 Id 用.分割，循环生成指向最终id的表达式，比如x=> x.a.b.Id
                var fieldName = IdField.GetPropertyName(false);
                //获取关联的类
                string typename = "";
                //如果外键名称不是‘id’，则根据model层的命名规则，它应该是xxxId，所以抹掉最后的 Id 应该是关联的类名
                if (fieldName.ToLower() != "id")
                {
                    fieldName = fieldName.Remove(fieldName.Length - 2);
                    typename = IdField.GetPropertyInfo().DeclaringType.GetSingleProperty(fieldName).PropertyType.Name;
                }
                //如果是 Id，则本身就是关联的类
                else
                {
                    typename = typeof(T).Name;
                }
                tableName.Add(typename);

            }
            //var test = DPWhere(baseQuery, dps, tableNameList, IdFields);
            //return baseQuery.DPWhere(baseQuery, wtmcontext, tableNameList, IdFields);

            // var dpsSetting = BaseVM.AllDPS;
            ParameterExpression pe = Expression.Parameter(typeof(T));
            Expression left1 = Expression.Constant(1);
            Expression right1 = Expression.Constant(1);
            Expression trueExp = Expression.Equal(left1, right1);
            Expression falseExp = Expression.NotEqual(left1, right1);
            Expression finalExp = null;
            int tindex = 0;
            //循环所有关联外键
            foreach (var IdField in IdFields)
            {
                bool mtm = false;
                Expression exp = trueExp;
                //将外键Id用.分割，循环生成指向最终id的表达式，比如x=> x.a.b.Id
                var fullname = IdField.GetPropertyName();
                string[] splits = fullname.Split('.');
                int leftindex = splits[0].IndexOf('[');
                if (leftindex > 0)
                {
                    mtm = true;
                    splits[0] = splits[0].Substring(0, leftindex);
                }
                Expression peid = Expression.MakeMemberAccess(pe, pe.Type.GetSingleProperty(splits[0]));
                Type middletype = null;
                if (mtm)
                {
                    middletype = peid.Type.GetGenericArguments()[0];

                }
                else
                {
                    for (int i = 1; i < splits.Length; i++)
                    {
                        peid = Expression.MakeMemberAccess(peid, peid.Type.GetSingleProperty(splits[i]));
                    }
                    middletype = (peid as MemberExpression).Member.DeclaringType;
                }
                //如果dps为空，则拼接一个返回假的表达式，这样就查询不出任何数据
                if (dps == null)
                {
                    exp = falseExp;
                }
                else
                {
                    var fieldName = IdField.GetPropertyName(false);
                    //如果外键名称不是‘id’，则根据model层的命名规则，它应该是xxxId，所以抹掉最后的 Id 应该是关联的类名
                    if (fieldName.ToLower() != "id")
                    {
                        fieldName = fieldName.Remove(fieldName.Length - 2);
                        var typeinfo = middletype.GetSingleProperty(fieldName);
                        //var IsTableName = tableName?.Where(x => x == fieldName).FirstOrDefault();
                        var IsTableName = tableName?.Where(x => x.ToLower() == typeinfo.PropertyType.Name.ToLower()).FirstOrDefault();
                        if (string.IsNullOrEmpty(IsTableName))
                        {
                            continue;
                        }
                        fieldName = IsTableName;
                        //typename = PropertyHelper.GetPropertyInfo(IdField).DeclaringType.GetProperty(fieldName).PropertyType.Name;
                    }
                    //如果是Id，则本身就是关联的类
                    else
                    {
                        fieldName = tableName[tindex];
                    }
                    var dpsSetting = wtmcontext.DataPrivilegeSettings;

                    //循环系统设定的数据权限，如果没有和关联类一样的表，则跳过
                    if (dpsSetting.Where(x => x.ModelName == fieldName).SingleOrDefault() == null)
                    {
                        continue;
                    }
                    //获取dps中关联到关联类的id列表
                    var ids = dps.Where(x => x.TableName == fieldName).Select(x => x.RelateId).ToList();
                    //如果没有关联的id，则拼接一个返回假的where，是语句查询不到任何数据
                    if (ids == null || ids.Count() == 0)
                    {
                        exp = falseExp;
                    }
                    //如果有关联 Id
                    else
                    {
                        //如果关联 Id 不包含null，则生成类似 x=> ids.Contains(x.a.b.Id) 这种条件
                        //如果关联 Id 包括null，则代表可以访问所有数据，就不需要再拼接where条件了
                        if (!ids.Contains(null))
                        {
                            if (mtm == true)
                            {
                                ParameterExpression midpe = Expression.Parameter(middletype);
                                Expression middleid = Expression.PropertyOrField(midpe, IdField.GetPropertyName(false));

                                var queryable = Expression.Call(
                                     typeof(Queryable),
                                     "AsQueryable",
                                     new Type[] { middletype },
                                     peid);

                                List<Guid> ddd = new List<Guid>();

                                exp = Expression.Call(
                                     typeof(Queryable),
                                     "Any",
                                     new Type[] { middletype },
                                     queryable,
                                     Expression.Lambda(typeof(Func<,>).MakeGenericType(middletype, typeof(bool)), ids.GetContainIdExpression(middletype, midpe, middleid).Body, new ParameterExpression[] { midpe }));

                            }
                            else
                            {
                                exp = ids.GetContainIdExpression(typeof(T), pe, peid).Body;
                            }
                        }
                    }
                }
                //把所有where里的条件用OR拼接在一起
                if (finalExp == null)
                {
                    finalExp = exp;
                }
                else
                {
                    finalExp = Expression.Or(finalExp, exp);
                    //finalExp = Expression.OrElse(finalExp, exp);
                }
                tindex++;
            }
            //如果没有进行任何修改，则还返回baseQuery
            if (finalExp == null)
            {
                return baseQuery;
            }
            else
            {
                //返回加入了where条件之后的baseQuery
                var query = baseQuery.Where(Expression.Lambda<Func<T, bool>>(finalExp, pe));
                return query;
            }
        }

        /// <summary>
        /// 自动加上本部门的数据过滤，实体继承 IUserGroup 的才会加。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="baseQuery"></param>
        /// <param name="wtmcontext"></param>
        /// <param name="containSubGroup">是否包含下级部门的</param>
        /// <returns></returns>
        public static IQueryable<T> DPWhereGroup<T>(this IQueryable<T> baseQuery,WTMContext wtmcontext,bool containSubGroup=true) where T : IUserGroup
        {
            if(containSubGroup)
            {
                var groups=wtmcontext.GetTenantGroups(wtmcontext.LoginUserInfo.TenantCode);

                var mygroups = wtmcontext.LoginUserInfo.Groups.Select(x => x.ID);
                var groupids=new List<Guid>();
                foreach (var g in mygroups)
                {
                    groupids.Add(g);
                    if (groups.Any(x => x.ParentId == g))
                    {
                        groupids.AddRange(GetChildren(groups, g));
                    }
                }
                return baseQuery.Where(x => groupids.Contains(x.UserGroupId));
            }
            else
            {
                var groups = wtmcontext.LoginUserInfo.Groups.Select(x => x.ID);

                return baseQuery.Where(x => groups.Contains(x.UserGroupId));
            }
        }
        /// <summary>
        /// 获取所有的下级部门
        /// </summary>
        /// <param name="groups"></param>
        /// <param name="parentId"></param>
        /// <returns></returns>
        private static List<Guid> GetChildren(List<SimpleGroup> groups,Guid parentId)
        {
            var children = new List<Guid>();
            var level1= groups.Where(x=>x.ParentId==parentId).Select(c=>c.ID).ToList();
            if (level1.Any())
            {
                children.AddRange(level1);//先添加所有的直接下级。
                foreach (var group in children)
                {
                    //循环这些直接下级还有没有下级，有则递归添加
                    if (groups.Any(x => x.ParentId == group))
                    {
                        children.AddRange(GetChildren(groups, group));
                    }
                }
            }
           
            return children;
        }
    }
}
