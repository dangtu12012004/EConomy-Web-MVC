using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;

namespace HacomShop.Web.Repositories
{
    public class SystemService
    {
        private readonly string _connectionString;
        private readonly string _backupFolder;
        private readonly string _databaseName;

        public SystemService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _backupFolder = configuration.GetValue<string>("BackupSettings:BackupFolder");
            _databaseName = configuration.GetValue<string>("BackupSettings:DatabaseName");

            // Tự động tạo thư mục nếu chưa tồn tại trên máy chủ
            if (!Directory.Exists(_backupFolder))
            {
                Directory.CreateDirectory(_backupFolder);
            }
        }

        // 1. CHỨC NĂNG SAO LƯU
        public string BackupDatabase()
        {
            string fileName = $"{_databaseName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string filePath = Path.Combine(_backupFolder, fileName);

            // Câu lệnh SQL Backup tiêu chuẩn
            string query = $@"BACKUP DATABASE [{_databaseName}] 
                             TO DISK = '{filePath}' 
                             WITH FORMAT, MEDIANAME = 'HacomShop_BR', NAME = 'Full Backup of {_databaseName}';";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }

            return fileName;
        }

        // 2. LẤY DANH SÁCH CÁC FILE ĐÃ SAO LƯU
        public List<string> GetBackupFiles()
        {
            var files = Directory.GetFiles(_backupFolder, "*.bak");
            var fileList = new List<string>();
            foreach (var file in files)
            {
                fileList.Add(Path.GetFileName(file));
            }
            // Sắp xếp file mới nhất lên đầu
            fileList.Sort((a, b) => b.CompareTo(a));
            return fileList;
        }

        // 3. CHỨC NĂNG PHỤC HỒI
        public void RestoreDatabase(string fileName)
        {
            string filePath = Path.Combine(_backupFolder, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Không tìm thấy file sao lưu!");
            }

            // Để Restore, ta cần ngắt toàn bộ kết nối đang hoạt động tới DB (chuyển sang SINGLE_USER)
            // Sau khi restore xong, trả lại quyền truy cập (MULTI_USER)
            string query = $@"
                USE master;
                ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                RESTORE DATABASE [{_databaseName}] FROM DISK = '{filePath}' WITH REPLACE;
                ALTER DATABASE [{_databaseName}] SET MULTI_USER;";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}