using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CompanyApp.Models;

namespace CompanyApp.DataAccess
{
    public static class DatabaseHelper
    {
        // ⚠️ ИЗМЕНИТЕ СТРОКУ ПОДКЛЮЧЕНИЯ НА ВАШУ
        private static string connectionString = "Server=LAPTOP-F74EGP3M\\SQLEXPRESS;Database=CompanyDB;Integrated Security=True;";

        // ========== Проверка подключения (для теста) ==========
        public static string TestConnection(out bool success)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    success = true;
                    return "Подключение успешно!";
                }
            }
            catch (Exception ex)
            {
                success = false;
                return $"Ошибка: {ex.Message}";
            }
        }

        // ========== Аутентификация по PIN ==========
        public static Employee Authenticate(int employeeId, string pin)
        {
            string query = "SELECT id, role FROM Employees WHERE id = @id AND is_deleted = 0 AND pin_code = @pin";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", employeeId);
                cmd.Parameters.AddWithValue("@pin", pin);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Employee
                        {
                            Id = reader.GetInt32(0),
                            Role = reader.GetString(1)
                        };
                    }
                }
            }
            return null;
        }

        // ========== Получение списка сотрудников ==========
        public static List<Employee> GetEmployees(bool includeDeleted = false)
        {
            var list = new List<Employee>();
            string query = @"
                SELECT e.id, e.first_name, e.last_name, e.middle_name, 
                       e.department_id, e.position_id, e.hire_date, e.termination_date,
                       e.email, e.phone, e.address, e.role, e.is_deleted, e.pin_code,
                       d.name AS DepartmentName, p.title AS PositionTitle
                FROM Employees e
                JOIN Departments d ON e.department_id = d.id
                JOIN Positions p ON e.position_id = p.id
                " + (includeDeleted ? "" : "WHERE e.is_deleted = 0");
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Employee
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            MiddleName = reader.IsDBNull(3) ? null : reader.GetString(3),
                            DepartmentId = reader.GetInt32(4),
                            PositionId = reader.GetInt32(5),
                            HireDate = reader.GetDateTime(6),
                            TerminationDate = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7),
                            Email = reader.GetString(8),
                            Phone = reader.IsDBNull(9) ? null : reader.GetString(9),
                            Address = reader.IsDBNull(10) ? null : reader.GetString(10),
                            Role = reader.GetString(11),
                            IsDeleted = reader.GetBoolean(12),
                            PinCode = reader.IsDBNull(13) ? null : reader.GetString(13),
                            DepartmentName = reader.GetString(14),
                            PositionTitle = reader.GetString(15)
                        });
                    }
                }
            }
            return list;
        }

        // ========== Получение одного сотрудника по ID ==========
        public static Employee GetEmployeeById(int id)
        {
            Employee emp = null;
            string query = @"
                SELECT e.id, e.first_name, e.last_name, e.middle_name, 
                       e.department_id, e.position_id, e.hire_date, e.termination_date,
                       e.email, e.phone, e.address, e.role, e.is_deleted, e.pin_code,
                       d.name AS DepartmentName, p.title AS PositionTitle
                FROM Employees e
                JOIN Departments d ON e.department_id = d.id
                JOIN Positions p ON e.position_id = p.id
                WHERE e.id = @id";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        emp = new Employee
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            MiddleName = reader.IsDBNull(3) ? null : reader.GetString(3),
                            DepartmentId = reader.GetInt32(4),
                            PositionId = reader.GetInt32(5),
                            HireDate = reader.GetDateTime(6),
                            TerminationDate = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7),
                            Email = reader.GetString(8),
                            Phone = reader.IsDBNull(9) ? null : reader.GetString(9),
                            Address = reader.IsDBNull(10) ? null : reader.GetString(10),
                            Role = reader.GetString(11),
                            IsDeleted = reader.GetBoolean(12),
                            PinCode = reader.IsDBNull(13) ? null : reader.GetString(13),
                            DepartmentName = reader.GetString(14),
                            PositionTitle = reader.GetString(15)
                        };
                    }
                }
            }
            return emp;
        }

        // ========== Добавление сотрудника ==========
        public static int AddEmployee(Employee emp)
        {
            string query = @"
                INSERT INTO Employees 
                (first_name, last_name, middle_name, department_id, position_id, hire_date, email, phone, address, role, pin_code)
                VALUES (@firstName, @lastName, @middleName, @depId, @posId, @hireDate, @email, @phone, @address, @role, @pin);
                SELECT SCOPE_IDENTITY();";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@firstName", emp.FirstName);
                cmd.Parameters.AddWithValue("@lastName", emp.LastName);
                cmd.Parameters.AddWithValue("@middleName", (object)emp.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@depId", emp.DepartmentId);
                cmd.Parameters.AddWithValue("@posId", emp.PositionId);
                cmd.Parameters.AddWithValue("@hireDate", emp.HireDate);
                cmd.Parameters.AddWithValue("@email", emp.Email);
                cmd.Parameters.AddWithValue("@phone", (object)emp.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@address", (object)emp.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@role", emp.Role);
                cmd.Parameters.AddWithValue("@pin", (object)emp.PinCode ?? DBNull.Value);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ========== Обновление сотрудника ==========
        public static void UpdateEmployee(Employee emp)
        {
            string query = @"
                UPDATE Employees SET
                    first_name = @firstName,
                    last_name = @lastName,
                    middle_name = @middleName,
                    department_id = @depId,
                    position_id = @posId,
                    hire_date = @hireDate,
                    email = @email,
                    phone = @phone,
                    address = @address,
                    role = @role,
                    pin_code = @pin
                WHERE id = @id";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", emp.Id);
                cmd.Parameters.AddWithValue("@firstName", emp.FirstName);
                cmd.Parameters.AddWithValue("@lastName", emp.LastName);
                cmd.Parameters.AddWithValue("@middleName", (object)emp.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@depId", emp.DepartmentId);
                cmd.Parameters.AddWithValue("@posId", emp.PositionId);
                cmd.Parameters.AddWithValue("@hireDate", emp.HireDate);
                cmd.Parameters.AddWithValue("@email", emp.Email);
                cmd.Parameters.AddWithValue("@phone", (object)emp.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@address", (object)emp.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@role", emp.Role);
                cmd.Parameters.AddWithValue("@pin", (object)emp.PinCode ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ========== Мягкое удаление ==========
        public static void DeleteEmployee(int id)
        {
            string query = "UPDATE Employees SET is_deleted = 1, termination_date = GETDATE() WHERE id = @id";
            ExecuteNonQuery(query, new SqlParameter("@id", id));
        }

        // ========== Восстановление сотрудника ==========
        public static void RestoreEmployee(int id)
        {
            string query = "UPDATE Employees SET is_deleted = 0, termination_date = NULL WHERE id = @id";
            ExecuteNonQuery(query, new SqlParameter("@id", id));
        }

        // ========== Получение списка отделов ==========
        public static List<Department> GetDepartments()
        {
            var list = new List<Department>();
            string query = "SELECT id, name, description FROM Departments WHERE is_deleted = 0";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Department
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                        });
                    }
                }
            }
            return list;
        }

        // ========== Получение списка должностей ==========
        public static List<Position> GetPositions()
        {
            var list = new List<Position>();
            string query = "SELECT id, title, description FROM Positions WHERE is_deleted = 0";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Position
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                        });
                    }
                }
            }
            return list;
        }

        // ========== Получение зарплат сотрудника ==========
        public static List<Salary> GetSalaries(int employeeId)
        {
            var list = new List<Salary>();
            string query = "SELECT id, employee_id, salary_amount, bonus_amount, effective_date, end_date FROM Salaries WHERE employee_id = @empId ORDER BY effective_date DESC";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@empId", employeeId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Salary
                        {
                            Id = reader.GetInt32(0),
                            EmployeeId = reader.GetInt32(1),
                            SalaryAmount = reader.GetDecimal(2),
                            BonusAmount = reader.GetDecimal(3),
                            EffectiveDate = reader.GetDateTime(4),
                            EndDate = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5)
                        });
                    }
                }
            }
            return list;
        }

        // ========== Добавление заявки на изменение ==========
        public static void AddChangeRequest(ChangeRequest req)
        {
            string query = @"
                INSERT INTO ChangeRequests (employee_id, field_name, new_value, status, created_date, comment)
                VALUES (@empId, @field, @newVal, 'Pending', GETDATE(), @comment)";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@empId", req.EmployeeId);
                cmd.Parameters.AddWithValue("@field", req.FieldName);
                cmd.Parameters.AddWithValue("@newVal", req.NewValue);
                cmd.Parameters.AddWithValue("@comment", (object)req.Comment ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ========== Отчёт по текучести ==========
        public static int GetTurnoverCount(DateTime start, DateTime end)
        {
            string query = "SELECT COUNT(*) FROM Employees WHERE termination_date BETWEEN @start AND @end AND is_deleted = 1";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // ========== Вспомогательный метод для ExecuteNonQuery ==========
        private static void ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}