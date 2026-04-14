namespace TestSystem.Base
{
    public static class CRUD
    {
        public static string Insert(string tableName, string cols, string vals)
        {
            string query = "INSERT Into " + tableName + " (" + cols + ") VALUES (" + vals + ")";
            return query;
        }
        public static string Select(string tableName, string idCol, int val)
        {
            string query = "Select * FROM " + tableName + " Where " + idCol + "=" + val;
            return query;
        }
        public static string Update(string tableName, string cols)
        {
            string query = "UPDATE " + tableName + " SET " + cols + " WHERE Id = @Id";
            return query;
        }

        public static string Delete(string tableName)
        {
            string query = "DELETE FROM " + tableName + " Where Id = @id";
            return query;
        }
    }
}
//INSERT INTO Student (id ,name,roll no) //Values (1, "Ali",20);

