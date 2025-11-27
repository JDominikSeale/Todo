using MySql.Data;
using MySql.Data.MySqlClient;
using System;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            myDB db = new myDB();
            //User user = new User("dom", "pword");
            //user.sID(db.login(user));
            //db.insertTodo("Christmas", "2025/12/25", "15:00", "Low", user);
            //db.getTodo(user);
            User user = start(db);
            if(user != null)
            {
                Console.WriteLine($"Hello {user.rName()}");
                while (true)
                {
                    ui(user, db);
                }
            }
        }

        static void ui(User u, myDB db)
        {
            List<string> options = new List<string> {"View Todo", "Create Todo", "Complete Todo"};
            for(int i = 0; i < options.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {options[i]}");
            }
            string optionSelect = Console.ReadLine();
            switch (optionSelect)
            {
                case "1":
                    viewTodoReturn(db, u);
                    break;

                case "2":
                    createTodo(db, u);
                    break;

                case "3":
                    completeTask(db, u);
                    break;
            }
        }

        static void completeTask(myDB db, User u)
        {
            Console.WriteLine("");
        }

        static void createTodo(myDB db, User u)
        {
            Task newTask = new Task();

            Console.WriteLine("Task Title");
            newTask.task = Console.ReadLine();
            Console.WriteLine("End Date");
            newTask.end_date = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("Custom End Time?(Y/N)");
            string YNoption = Console.ReadLine();
            string endTime = DateTime.Now.ToString("HH:mm:");
            if (YNoption == "Y" || YNoption == "y")
            {
                Console.WriteLine("Insert Time: ");
                endTime = Console.ReadLine();
            }
            newTask.end_time = endTime;
            newTask.user = u;
            Console.WriteLine("Importance (Low, Medium, High)");
            newTask.importance = Console.ReadLine();
            db.insertTodo(newTask);
        }

        static void viewTodoReturn(myDB db, User u)
        {
            List<Task> task = db.getTodo(u);
            Console.WriteLine(task.Count);
            foreach (Task t in task)
            {
                string msg = $"{t.id} - {t.task} - {t.created_date} - {t.created_time} - {t.importance}";
                Console.WriteLine(msg);
            }
        }

        static User start(myDB db)
        {
            string username;
            string password;
            int id = 0;
            User u = null;
            while (id == 0)
            {
                Console.Write("Insert Username: ");
                username = Console.ReadLine();

                Console.Write("Insert Password: ");
                password = Console.ReadLine();

                u = new User(username, password);
                id = db.login(u);

                if (id == 0)
                {
                    Console.WriteLine("Invalid username or password. Try again.\n");
                }
            }
            u.sID(id);
            return u;
        }
    }

    public class myDB
    {
        private MySqlConnection conn;
        private string myConnectionString;
        public myDB()
        {
            myConnectionString = "server=127.0.0.1;uid=root;" +
                "pwd=root;database=todo_app";

            try
            {
                this.conn = new MySql.Data.MySqlClient.MySqlConnection();
                this.conn.ConnectionString = myConnectionString;
                this.conn.Open();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void completeTask(int id)
        {
            DateTime curDate = DateTime.Today;
            curDate.ToString("yyyy/mm/dd");
            string curTime = DateTime.Now.ToString("HH:mm");

            string query = "UPDATE todo SET complete_date = @curDate, complete_time = @curTime WHERE id = @id";
            using (MySqlCommand cmd = new MySqlCommand(query, this.conn))
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@curDate", curDate);
                cmd.Parameters.AddWithValue("@curTime", curTime);
                object row = cmd.ExecuteNonQuery();
                if (row != null && row != DBNull.Value)
                {
                    Console.WriteLine("Task Complete! Congrats!");
                }
            }
        }

        public void insertTodo(Task t)
        {
            string query = "INSERT INTO todo(task, end_date, end_time, importance, user) VALUES(@task, @end_date, @end_time, @importance, @user)";
            using (MySqlCommand cmd = new MySqlCommand(query, this.conn))
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@task", t.task);
                cmd.Parameters.AddWithValue("@end_date", t.end_date);
                cmd.Parameters.AddWithValue("@end_time", t.end_date);
                cmd.Parameters.AddWithValue("@importance", t.importance);
                cmd.Parameters.AddWithValue("@user", t.user.rIId());
                object row = cmd.ExecuteNonQuery();
                if (row != null && row != DBNull.Value)
                {
                    Console.WriteLine(row);
                }
                else
                {
                    Console.WriteLine("No row affected");
                }
            }
        } 

        public List<Task> getTodo(User u)
        {
            string query = "SELECT id, task, created_date, created_time, end_date, end_time, importance FROM todo WHERE complete_date IS NULL AND user = @id";
            List<Task> result = new List<Task>();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, this.conn))
                {
                    cmd.Parameters.AddWithValue("@id", u.rIId());
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Task t = new Task();
                            t.id = reader.GetInt32("id");
                            t.task = reader.GetString("task");
                            t.created_date = reader.GetDateTime("created_date");
                            t.created_time = reader.GetString("created_time");
                            t.end_date = reader.GetDateTime("end_date");
                            t.end_time = reader.GetString("end_time");
                            t.importance = reader.GetString("importance");
                            result.Add(t);
                        }
                    }
                }
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }

        public int login(User u)
        {
            try
            {
                string sql = "SELECT user_id FROM user_info WHERE user_name = @user_name AND user_password = @user_password";

                using (MySqlCommand cmd = new MySqlCommand(sql, this.conn))
                {
                    cmd.Parameters.AddWithValue("@user_name", u.rName());
                    cmd.Parameters.AddWithValue("user_password", u.rPassword());
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }

                    return 0; 
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return 0;
            }
        }
    }

    public class Task
    {
        public int id {  get; set; }
        public string task {  get; set; }
        public DateTime created_date { get; set; }
        public string created_time { get; set; }
        public DateTime end_date { get; set; }
        public string end_time { get; set; }
        public string importance { get; set; }
        public User user { get; set; }
        public DateTime completed_date { get; set; }
        public string complete_time { get; set; }
    }

    public class User
    {
        private string name;
        private string password;
        private int id;

        public User(string name, string password)
        {
            this.name = name;
            this.password = password;
        }

        public string rName()
        {
            return this.name;
        }

        public string rPassword()
        {
            return this.password;
        }

        public int rIId()
        {
            return this.id;
        }
        public string rSId() 
        {
            return this.id.ToString();
        }

        public void sID(int id)
        {
            this.id = id;
        }

    }
}