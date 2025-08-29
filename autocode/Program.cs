using System;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Text;
using System.IO;
using System.Data;
using System.Text.Unicode;
using MySqlX.XDevAPI.Relational;
using Mysqlx.Crud;
using System.Data.SqlTypes;

namespace codeauto
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Xin chào các bạn!");
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Chon chuc nang hoat dong:");
                Console.WriteLine("1. Test ket noi");
                Console.WriteLine("2. Show 1  bang");
                Console.WriteLine("3. Hien du lieu trong bang");
                Console.WriteLine("4. sinh ra code db");
                Console.WriteLine("5. sinh ra code module 1 bang");
                Console.WriteLine("6. sinh ra code module all bang");
                Console.WriteLine("7. sinh ra code controller all bang");
                Console.WriteLine("8. sinh ra code router all bang");
                Console.WriteLine("9. sinh ra code liên kết bang");
                Console.WriteLine("10. Ket thuc");
                Console.Write("Chon thao tac: ");
                string c = Console.ReadLine();
                string bang = "";
                switch (c)
                {
                    case "10": return;
                    case "1":
                        testconnect();
                        Console.ReadKey();
                        break;
                    case "2":
                        bang = Console.ReadLine();
                        viewfield(bang);
                        Console.ReadKey();
                        break;
                    case "3":
                        bang = Console.ReadLine();
                        viewdata(bang);
                        Console.ReadKey();
                        break;
                    case "4":
                        bang = Console.ReadLine();
                        createcodedb();
                        Console.ReadKey();
                        break;
                    case "5":
                        bang = Console.ReadLine();
                        createacodeModule(bang);
                        Console.ReadKey();
                        break;
                    case "6":
                        bang = Console.ReadLine();
                        createallcodeModule();
                        Console.ReadKey();
                        break;
                    case "7":
                        bang = Console.ReadLine();
                        createallcodeController();
                        Console.ReadKey();
                        break;
                    case "8":
                        bang = Console.ReadLine();
                        createallcodeRouter();
                        Console.ReadKey();
                        break;
                    default:
                        bang = Console.ReadLine();
                        createlk();
                        Console.ReadKey();
                        break;
                }

            }
            //lay ve danh sach table
            //StreamWriter fs = new StreamWriter("data.txt");
            //fs.WriteLine("fdjksajf");
            //fs.Close();

            //Console.ReadKey();

        }

        public static void viewfield(string table)
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();
                string tableName = table;

                MySqlCommand command = new MySqlCommand($"DESCRIBE {tableName}", connection);

                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                //DataTable dataTable = new DataTable();
                // Đổ dữ liệu vào DataTable
                //adapter.Fill(dataTable);
                MySqlDataReader reader = command.ExecuteReader();

                // Đọc và in ra thông tin cấu trúc của bảng
                while (reader.Read())
                {
                    string fieldName = reader.GetString("Field");
                    string fieldType = reader.GetString("Type");
                    Console.WriteLine($"Trường: {fieldName}, Kiểu: {fieldType}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }

        public static void viewdata(string table)
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();
                string tableName = table;

                MySqlCommand command = new MySqlCommand($"Select * from {tableName}", connection);

                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                // Đổ dữ liệu vào DataTable
                adapter.Fill(dataTable);


                // Đọc và in ra thông tin cấu trúc của bảng
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    for (int j = 0; j < dataTable.Columns.Count; j++)
                    {
                        Console.Write("\t{0}", dataTable.Rows[i][j].ToString());
                    }
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }

        public static void testconnect()
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();

                // Kết nối thành công, thực hiện các thao tác trên cơ sở dữ liệu
                Console.WriteLine("Kết nối thành công!");

                MySqlCommand command = new MySqlCommand("SHOW TABLES", connection);
                MySqlDataReader reader = command.ExecuteReader();

                Console.WriteLine("Các bảng trong cơ sở dữ liệu:");

                // Đọc và in ra tên các bảng
                while (reader.Read())
                {
                    Console.WriteLine(reader.GetString(0));

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }
        public static void createcodedb()
        {
            try
            {

                // Đọc dữ liệu từ file data.txt
                string dataFilePath = "data.txt";

                if (!File.Exists(dataFilePath))
                {
                    Console.WriteLine("Lỗi: File data.txt không tồn tại!");
                    return;
                }

                string[] line = File.ReadAllLines(dataFilePath);

                if (line.Length < 5)
                {
                    Console.WriteLine("Lỗi: File data.txt không đủ dữ liệu!");
                    return;
                }

                string host = line[0].Trim();
                string user = line[1].Trim();
                string password = line[2].Trim();
                string database = line[3].Trim();
                string baseFolderPath = line[4].Trim();

                // Kiểm tra xem đường dẫn có hợp lệ không
                if (!Directory.Exists(baseFolderPath))
                {
                    Console.WriteLine($"Lỗi: Thư mục {baseFolderPath} không tồn tại!");
                    return;
                }

                // Tạo thư mục common nếu chưa có
                string folderPath = Path.Combine(baseFolderPath, "common");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                    Console.WriteLine($"Thư mục common đã được tạo tại");
                }
                else
                {
                    Console.WriteLine($"Thư mục common đã tồn tại");
                }

                // Tạo nội dung file db.js
                string jsContent = $"const mysql = require('mysql');\n" +
                                   $"const db = mysql.createConnection({{\n" +
                                   $"  host: '{host}',\n" +
                                   $"  user: '{user}',\n" +
                                   $"  password: '{password}',\n" +
                                   $"  database: '{database}'\n" +
                                   $"}});\n\n" +
                                   $"module.exports = db;\n";

                // Ghi file db.js vào thư mục common
                string filePath = Path.Combine(folderPath, "db.js");
                File.WriteAllText(filePath, jsContent);

                Console.WriteLine($"File đã được tạo thành công tại");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
        }

        public static void createacodeModule(string table)
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);
            string baseFolderPath = line[4].Trim();

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();
                string tableName = table;

                string primaryKey = "";

                //Kết nối riêng để lấy khóa chính
                using (MySqlConnection conn1 = new MySqlConnection(connectionString))
                {
                    conn1.Open();
                    using (MySqlCommand pkCommand = new MySqlCommand($"SHOW KEYS FROM {tableName} WHERE Key_name = 'PRIMARY'", conn1))
                    using (MySqlDataReader pkReader = pkCommand.ExecuteReader())
                    {
                        if (pkReader.Read())
                        {
                            primaryKey = pkReader["Column_name"].ToString();
                        }
                    }
                } //Kết nối 1 tự động đóng sau khi xong

                if (string.IsNullOrEmpty(primaryKey))
                {
                    Console.WriteLine($"Không tìm thấy khóa chính cho bảng {tableName}!");
                    return;
                }

                string modelName = Char.ToUpper(tableName[0]) + tableName.Substring(1);
                //Tạo thư mục nếu chưa có
                string folderPath = Path.Combine(baseFolderPath, "models");
                Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, $"{tableName}.model.js");

                string s = $"const db = require(\"../common/db\");\n";
                s += $"const {modelName} = ({tableName}) => {{\n";

                //Kết nối riêng để lấy danh sách cột
                using (MySqlConnection conn2 = new MySqlConnection(connectionString))
                {
                    conn2.Open();
                    using (MySqlCommand command = new MySqlCommand($"DESCRIBE {tableName}", conn2))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fieldName = reader["Field"].ToString();
                            s += $"  this.{fieldName} = {tableName}.{fieldName};\n";
                        }
                    }
                } //Kết nối 2 tự động đóng

                s += "};\n";

                s += $"{modelName}.getById = ({primaryKey}, callback) => {{\n";
                s += $"  const sqlString = \"SELECT * FROM {tableName} WHERE {primaryKey} = ? \";\n";
                s += $"  db.query(sqlString, [{primaryKey}], (err, result) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      return callback(err);\n";
                s += $"    }}\n";
                s += $"    callback(result);\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.getAll = (callback) => {{\n";
                s += $"  const sqlString = \"SELECT * FROM {tableName} \";\n";
                s += $"  db.query(sqlString, (err, result) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      return callback(err);\n";
                s += $"    }}\n";
                s += $"    callback(result);\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.insert = ({tableName}, callBack) => {{\n";
                s += $"  const sqlString = \"INSERT INTO {tableName} SET ?\";\n";
                s += $"  db.query(sqlString, [{tableName}], (err, res) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      callBack(err);\n";
                s += $"      return;\n";
                s += $"    }}\n";
                s += $"    callBack(new {{{primaryKey} : res.insertId, ...{tableName} }});\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.update = ({tableName}, {primaryKey}, callBack) => {{\n";
                s += $"  const sqlString = \"UPDATE {tableName} SET ? WHERE {primaryKey} = ?\";\n";
                s += $"  db.query(sqlString, [{tableName}, {primaryKey}], (err, res) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      callBack(err);\n";
                s += $"      return;\n";
                s += $"    }}\n";
                s += $"    callBack(\"Cập nhật {tableName} {primaryKey} = \" + \"{primaryKey}\" + \" thành công\");\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.delete = ({primaryKey}, callBack) => {{\n";
                s += $"  db.query(\"DELETE FROM {tableName} WHERE {primaryKey} = ?\", [{primaryKey}], (err, res) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      callBack(err);\n";
                s += $"      return;\n";
                s += $"    }}\n";
                s += $"    callBack(\"Xóa {tableName} {primaryKey} = \" + \"{primaryKey}\" + \" thành công\");\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"module.exports = {modelName};\n";

                //Ghi vào file
                File.WriteAllText(filePath, s);

                Console.WriteLine($"File {filePath} đã được tạo thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }
        public static void createallcodeModule()
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);
            string baseFolderPath = line[4].Trim();

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();

                MySqlCommand command = new MySqlCommand("SHOW TABLES", connection);
                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string tableName = reader.GetString(0);
                    Console.WriteLine($"- Đang xử lý bảng: {tableName}");
                    Giendia(tableName, connectionString, baseFolderPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }
        public static void Giendia(string tableName, string connectionString, string baseFolderPath)
        {
            try
            {
                string primaryKey = "";

                //Kết nối riêng để lấy khóa chính
                using (MySqlConnection conn1 = new MySqlConnection(connectionString))
                {
                    conn1.Open();
                    using (MySqlCommand pkCommand = new MySqlCommand($"SHOW KEYS FROM {tableName} WHERE Key_name = 'PRIMARY'", conn1))
                    using (MySqlDataReader pkReader = pkCommand.ExecuteReader())
                    {
                        if (pkReader.Read())
                        {
                            primaryKey = pkReader["Column_name"].ToString();
                        }
                    }
                } //Kết nối 1 tự động đóng sau khi xong

                if (string.IsNullOrEmpty(primaryKey))
                {
                    Console.WriteLine($"Không tìm thấy khóa chính cho bảng {tableName}!");
                    return;
                }

                string modelName = Char.ToUpper(tableName[0]) + tableName.Substring(1);
                //Tạo thư mục nếu chưa có
                string folderPath = Path.Combine(baseFolderPath, "models");
                Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, $"{tableName}.model.js");

                string s = $"const db = require(\"../common/db\");\n";
                s += $"const {modelName} = ({tableName}) => {{\n";

                //Kết nối riêng để lấy danh sách cột
                using (MySqlConnection conn2 = new MySqlConnection(connectionString))
                {
                    conn2.Open();
                    using (MySqlCommand command = new MySqlCommand($"DESCRIBE {tableName}", conn2))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fieldName = reader["Field"].ToString();
                            s += $"  this.{fieldName} = {tableName}.{fieldName};\n";
                        }
                    }
                } //Kết nối 2 tự động đóng

                s += "};\n";

                s += $"{modelName}.getById = ({primaryKey}, callback) => {{\n";
                s += $"  const sqlString = \"SELECT * FROM {tableName} WHERE {primaryKey} = ? \";\n";
                s += $"  db.query(sqlString, [{primaryKey}], (err, result) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      return callback(err);\n";
                s += $"    }}\n";
                s += $"    callback(result);\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.getAll = (callback) => {{\n";
                s += $"  const sqlString = \"SELECT * FROM {tableName} \";\n";
                s += $"  db.query(sqlString, (err, result) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      return callback(err);\n";
                s += $"    }}\n";
                s += $"    callback(result);\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.insert = ({tableName}, callBack) => {{\n";
                s += $"  const sqlString = \"INSERT INTO {tableName} SET ?\";\n";
                s += $"  db.query(sqlString, [{tableName}], (err, res) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      callBack(err);\n";
                s += $"      return;\n";
                s += $"    }}\n";
                s += $"    callBack(new {{{primaryKey} : res.insertId, ...{tableName} }});\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.update = ({tableName}, {primaryKey}, callBack) => {{\n";
                s += $"  const sqlString = \"UPDATE {tableName} SET ? WHERE {primaryKey} = ?\";\n";
                s += $"  db.query(sqlString, [{tableName}, {primaryKey}], (err, res) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      callBack(err);\n";
                s += $"      return;\n";
                s += $"    }}\n";
                s += $"    callBack(\"Cập nhật {tableName} {primaryKey} = \" + \"{primaryKey}\" + \" thành công\");\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"{modelName}.delete = ({primaryKey}, callBack) => {{\n";
                s += $"  db.query(\"DELETE FROM {tableName} WHERE {primaryKey} = ?\", [{primaryKey}], (err, res) => {{\n";
                s += $"    if (err) {{\n";
                s += $"      callBack(err);\n";
                s += $"      return;\n";
                s += $"    }}\n";
                s += $"    callBack(\"Xóa {tableName} {primaryKey} = \" + \"{primaryKey}\" + \" thành công\");\n";
                s += $"  }});\n";
                s += $"}};\n";

                s += $"module.exports = {modelName};\n";

                //Ghi vào file
                File.WriteAllText(filePath, s);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xử lý bảng {tableName}: {ex.Message}");
            }
        }

        public static void createallcodeController()
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);
            string baseFolderPath = line[4].Trim();

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();

                MySqlCommand command = new MySqlCommand("SHOW TABLES", connection);
                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string tableName = reader.GetString(0);
                    Console.WriteLine($"- Đang xử lý bảng: {tableName}");
                    createcotroller(tableName, baseFolderPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }
        public static void createcotroller(string tableName, string baseFolderPath)
        {
            try
            {
                //Tạo thư mục nếu chưa có
                string folderPath = Path.Combine(baseFolderPath, "controllers");
                Directory.CreateDirectory(folderPath);

                //Định dạng tên Model (viết hoa chữ cái đầu)
                string modelName = Char.ToUpper(tableName[0]) + tableName.Substring(1);

                //Định dạng đường dẫn file
                string filePath = Path.Combine(folderPath, $"{tableName}.controller.js");

                //Xây dựng nội dung file bằng s +=
                string s = "";
                s += "const " + modelName + " = require(\"../models/" + tableName + ".model\");\n";
                s += "module.exports = {\n";

                //getAll
                s += "  getAll: (req, res) => {\n";
                s += "    " + modelName + ".getAll((result) => {\n";
                s += "      res.send(result);\n";
                s += "    });\n";
                s += "  },\n";

                //getById
                s += "  getById: (req, res) => {\n";
                s += "    const id = req.params.id;\n";
                s += "    " + modelName + ".getById(id, (result) => {\n";
                s += "      res.send(result);\n";
                s += "    });\n";
                s += "  },\n";

                //insert
                s += "  insert: (req, res) => {\n";
                s += "    const " + tableName + " = req.body;\n";
                s += "    " + modelName + ".insert(" + tableName + ", (result) => {\n";
                s += "      res.send(result);\n";
                s += "    });\n";
                s += "  },\n";

                //update
                s += "  update: (req, res) => {\n";
                s += "    const " + tableName + " = req.body;\n";
                s += "    const id = req.params.id;\n";
                s += "    " + modelName + ".update(" + tableName + ", id, (result) => {\n";
                s += "      res.send(result);\n";
                s += "    });\n";
                s += "  },\n";

                //delete
                s += "  delete: (req, res) => {\n";
                s += "    const id = req.params.id;\n";
                s += "    " + modelName + ".delete(id, (result) => {\n";
                s += "      res.send(result);\n";
                s += "    });\n";
                s += "  },\n";
                s += "};\n";

                //Ghi nội dung vào file
                File.WriteAllText(filePath, s);

                Console.WriteLine($"File {filePath} đã được tạo thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
        }

        public static void createallcodeRouter()
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);
            string baseFolderPath = line[4].Trim();

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();

                MySqlCommand command = new MySqlCommand("SHOW TABLES", connection);
                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string tableName = reader.GetString(0);
                    Console.WriteLine($"- Đang xử lý bảng: {tableName}");
                    createRouter(tableName, baseFolderPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }
        public static void createRouter(string tableName, string baseFolderPath)
        {
            try
            {
                //tạo folder để lưu tập
                string folderPath = Path.Combine(baseFolderPath, "routes");
                Directory.CreateDirectory(folderPath); // tạo ra folder nếu chưa có

                //tạo chữ tiêu chuẩn
                string modelName = tableName.ToLower();

                //định dạng đường dẫn
                string filePath = Path.Combine(folderPath, $"{tableName}.route.js");

                //xây dựng nội dung file
                string s = "";
                s += "var express = require('express');\n";
                s += "var router = express.Router();\n";
                s += "const " + modelName + "Controller = require(\"../controllers/" + modelName + ".controller\");\n";
                s += "router.get('/', " + modelName + "Controller.getAll);\n";
                s += "router.get('/:id',  " + modelName + "Controller.getById);\n";
                s += "router.post('/',  " + modelName + "Controller.insert);\n";
                s += "router.put('/:id',  " + modelName + "Controller.update);\n";
                s += "router.delete('/:id', " + modelName + "Controller.delete);\n";

                s += "module.exports = router;\n";

                //ghi nội dung vào file
                File.WriteAllText (filePath, s);

                Console.WriteLine($"File {filePath} đã được lưu thành công!");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
        }
        public static void createlk()
        {
            string[] line = File.ReadAllLines("data.txt");
            string connectionString = string.Format("server={0};user={1};password={2};database={3}", line[0], line[1], line[2], line[3]);

            // Tạo kết nối
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                // Mở kết nối
                connection.Open();

                // Kết nối thành công, thực hiện các thao tác trên cơ sở dữ liệu
                Console.WriteLine("Kết nối thành công!");

                MySqlCommand command = new MySqlCommand("SHOW TABLES", connection);
                MySqlDataReader reader = command.ExecuteReader();

                // Đọc và in ra tên các bảng
                while (reader.Read())
                {
                    string tableName = reader.GetString(0);
                    string modelName = tableName.ToLower();
                    string s = "";
                    s += "var "+ modelName + "Router = require('./routes/"+ modelName +".route');\n";
                    s += "app.use('/"+ modelName +"s', "+ modelName +"Router);";
                    Console.WriteLine(s);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết nối đến cơ sở dữ liệu: {ex.Message}");
            }
            finally
            {
                // Đóng kết nối
                connection.Close();
            }
        }
    }
}
