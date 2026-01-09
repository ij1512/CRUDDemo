using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using CRUDDemo.Models;

namespace CRUDDemo.DataAccess
{
    /// <summary>
    /// Repository class for Employee CRUD operations using SQL Server stored procedures
    /// </summary>
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["EmployeeDBConnection"].ConnectionString;
        }

        /// <summary>
        /// Creates a new employee record
        /// </summary>
        /// <param name="employee">Employee object containing employee details</param>
        /// <returns>Returns the newly created EmployeeId, or -1 if creation failed</returns>
        public int CreateEmployee(Employee employee)
        {
            int employeeId = -1;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_CreateEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                    command.Parameters.AddWithValue("@LastName", employee.LastName);
                    command.Parameters.AddWithValue("@Email", employee.Email);
                    command.Parameters.AddWithValue("@Phone", employee.Phone);
                    command.Parameters.AddWithValue("@Department", employee.Department);
                    command.Parameters.AddWithValue("@Salary", employee.Salary);

                    SqlParameter outputParameter = new SqlParameter("@EmployeeId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParameter);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        employeeId = Convert.ToInt32(outputParameter.Value);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error creating employee: {ex.Message}", ex);
                    }
                }
            }

            return employeeId;
        }

        /// <summary>
        /// Retrieves all employees from the database
        /// </summary>
        /// <returns>List of all Employee objects</returns>
        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetAllEmployees", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                employees.Add(MapDataReaderToEmployee(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error retrieving employees: {ex.Message}", ex);
                    }
                }
            }

            return employees;
        }

        /// <summary>
        /// Retrieves a single employee by EmployeeId
        /// </summary>
        /// <param name="employeeId">The unique identifier of the employee</param>
        /// <returns>Employee object if found, otherwise null</returns>
        public Employee GetEmployeeById(int employeeId)
        {
            Employee employee = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetEmployeeById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                employee = MapDataReaderToEmployee(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error retrieving employee: {ex.Message}", ex);
                    }
                }
            }

            return employee;
        }

        /// <summary>
        /// Updates an existing employee record
        /// </summary>
        /// <param name="employee">Employee object with updated information</param>
        /// <returns>Returns the number of rows affected (1 if successful, 0 if not found)</returns>
        public int UpdateEmployee(Employee employee)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_UpdateEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                    command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                    command.Parameters.AddWithValue("@LastName", employee.LastName);
                    command.Parameters.AddWithValue("@Email", employee.Email);
                    command.Parameters.AddWithValue("@Phone", employee.Phone);
                    command.Parameters.AddWithValue("@Department", employee.Department);
                    command.Parameters.AddWithValue("@Salary", employee.Salary);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error updating employee: {ex.Message}", ex);
                    }
                }
            }

            return rowsAffected;
        }

        /// <summary>
        /// Deletes an employee record by EmployeeId
        /// </summary>
        /// <param name="employeeId">The unique identifier of the employee to delete</param>
        /// <returns>Returns the number of rows affected (1 if successful, 0 if not found)</returns>
        public int DeleteEmployee(int employeeId)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_DeleteEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error deleting employee: {ex.Message}", ex);
                    }
                }
            }

            return rowsAffected;
        }

        /// <summary>
        /// Maps SqlDataReader to Employee object
        /// </summary>
        /// <param name="reader">SqlDataReader containing employee data</param>
        /// <returns>Employee object</returns>
        private Employee MapDataReaderToEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                FirstName = reader["FirstName"].ToString(),
                LastName = reader["LastName"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"].ToString(),
                Department = reader["Department"].ToString(),
                Salary = Convert.ToDecimal(reader["Salary"]),
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                ModifiedDate = Convert.ToDateTime(reader["ModifiedDate"])
            };
        }
    }
}

