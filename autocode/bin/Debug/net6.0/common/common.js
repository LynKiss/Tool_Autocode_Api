const mysql = require('mysql');
const db = mysql.createConnection({
  host: 'localhost',
  user: 'root',
    password: 'WJ28@krhps',
  database: 'CuaHangHoa'
});

module.exports = db;
