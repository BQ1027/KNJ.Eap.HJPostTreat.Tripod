using KNJ.Eap.HJPostTreat.Tripod.Utils;
using knj.Db.Entity;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KNJ.Eap.HJPostTreat.Tripod.Db
{
    public class DbContext
    {
        public DbContext()
        {
            Db = new SqlSugar.SqlSugarScope(new ConnectionConfig()
            {
                ConnectionString = "DataSource=" + AppDomain.CurrentDomain.BaseDirectory + "EAP.db",
                DbType = DbType.Sqlite,
                InitKeyType = InitKeyType.Attribute,//从特性读取主键和自增列信息
                IsAutoCloseConnection = true,//开启自动释放模式和EF原理一样我就不多解释了

            });
            //调式代码 用来打印SQL 
            Db.Aop.OnLogExecuting = (sql, pars) =>
            {
                Console.WriteLine(sql + "\r\n" +
                    Db.Utilities.SerializeObject(pars.ToDictionary(it => it.ParameterName, it => it.Value)));
                Console.WriteLine();
            };

        }


        public SqlSugarScope Db;//用来处理事务多表查询和复杂的操作
        //public SimpleClient<AlarmInfo> AlarmDb { get { return new SimpleClient<AlarmInfo>(Db); } }
        public SimpleClient<AndonRecord> AndonRecordDb { get { return new SimpleClient<AndonRecord>(Db); } }
        public SimpleClient<AlarmRecord> AlarmRecordDb { get { return new SimpleClient<AlarmRecord>(Db); } }
        public SimpleClient<ProductionRecord> ProductionRecordDb { get { return new SimpleClient<ProductionRecord>(Db); } }
        public SimpleClient<ParameterRecord> ParameterRecordDb { get { return new SimpleClient<ParameterRecord>(Db); } }
        public SimpleClient<SecsMessageRecord> SecsMessageRecordDb { get { return new SimpleClient<SecsMessageRecord>(Db); } }


        //public SimpleClient<UserInfo> UserDb { get { return new SimpleClient<UserInfo>(Db); } }
        //public SimpleClient<SysDict> DictDb { get { return new SimpleClient<SysDict>(Db); } }
        //public SimpleClient<SysLog> LogDb { get { return new SimpleClient<SysLog>(Db); } }
        //public SimpleClient<MotorRecord> MotorRecordDb { get { return new SimpleClient<MotorRecord>(Db); } }
        //public SimpleClient<ProductionLog> ProductionLogDb { get { return new SimpleClient<ProductionLog>(Db); } }
        //public SimpleClient<RecipeRecord> RecipeRecordDb { get { return new SimpleClient<RecipeRecord>(Db); } }
        //public SimpleClient<ProductionRecord> ProductionRecordDb { get { return new SimpleClient<ProductionRecord>(Db); } }


    }
}
