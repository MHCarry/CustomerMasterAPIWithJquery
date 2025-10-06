using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;

namespace CustomerMasterAPIWithJquery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]//https://localhost:7240/
    public class CustomerMasterAPIController : ControllerBase
    {


        // Model
        public class CustomerMasterModel
        {
            public int Id { get; set; }
            public string CustCode { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string ContactPerson { get; set; } = string.Empty;
            public string Branch { get; set; } = string.Empty;
            public int BranchId { get; set; }
            public string Address1 { get; set; } = string.Empty;
            public string Address2 { get; set; } = string.Empty;
            public string Country { get; set; } = string.Empty;
            public string State { get; set; } = string.Empty;
            public string City { get; set; } = string.Empty;
            public int? PinCode { get; set; }
            public string EmailId { get; set; } = string.Empty;
            public double? Mobile { get; set; }
            public double? Telephone { get; set; }
            public string Fax { get; set; } = string.Empty;
            public string Website { get; set; } = string.Empty;
            public string GSTIN { get; set; } = string.Empty;
            public string Remarks { get; set; } = string.Empty;
            public int? CountryId { get; set; }
            public int? StateId { get; set; }
            public int? CityId { get; set; }
        }

        // Connection string
        private readonly string _connectionString = @"Data Source =DESKTOP-NQN3M1S\SQLEXPRESS; Initial Catalog =MVC_ERP; Integrated Security = True";

        // GET: api/CustomerMasterAPI
        [HttpGet]
      
        public ActionResult<List<CustomerMasterModel>> GetAllCustomers()
        {
            var customers = new List<CustomerMasterModel>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllCustomerMaster", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        customers.Add(new CustomerMasterModel
                        {
                            Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                            CustCode = row["CustCode"] != DBNull.Value ? row["CustCode"].ToString() : string.Empty,
                            CustomerName = row["CustName"] != DBNull.Value ? row["CustName"].ToString() : string.Empty,
                            ContactPerson = row["ContactPerson"] != DBNull.Value ? row["ContactPerson"].ToString() : string.Empty,
                            Branch = row["Branch"] != DBNull.Value ? row["Branch"].ToString() : string.Empty,
                            BranchId = row["BranchId"] != DBNull.Value ? Convert.ToInt32(row["BranchId"]) : 0,
                            Address1 = row["Address1"] != DBNull.Value ? row["Address1"].ToString() : string.Empty,
                            Address2 = row["Address2"] != DBNull.Value ? row["Address2"].ToString() : string.Empty,
                            Country = row["Country"] != DBNull.Value ? row["Country"].ToString() : string.Empty,
                            State = row["State"] != DBNull.Value ? row["State"].ToString() : string.Empty,
                            City = row["City"] != DBNull.Value ? row["City"].ToString() : string.Empty,
                            PinCode = row["PinCode"] != DBNull.Value ? Convert.ToInt32(row["PinCode"]) : (int?)null,
                            EmailId = row["EmailID"] != DBNull.Value ? row["EmailID"].ToString() : string.Empty,
                            Mobile = row["Mobile"] != DBNull.Value ? Convert.ToDouble(row["Mobile"]) : (double?)null,
                            Telephone = row["Telephone"] != DBNull.Value ? Convert.ToDouble(row["Telephone"]) : (double?)null,
                            Fax = row["Fax"] != DBNull.Value ? row["Fax"].ToString() : string.Empty,
                            Website = row["Website"] != DBNull.Value ? row["Website"].ToString() : string.Empty,
                            GSTIN = row["GSTIN"] != DBNull.Value ? row["GSTIN"].ToString() : string.Empty,
                            Remarks = row["Remarks"] != DBNull.Value ? row["Remarks"].ToString() : string.Empty,
                            CountryId = row["CountryId"] != DBNull.Value ? Convert.ToInt32(row["CountryId"]) : (int?)null,
                            StateId = row["StateId"] != DBNull.Value ? Convert.ToInt32(row["StateId"]) : (int?)null,
                            CityId = row["CityId"] != DBNull.Value ? Convert.ToInt32(row["CityId"]) : (int?)null
                        });
                    }
                }
            }

            return Ok(customers);
        }

        // GET: api/CustomerMasterAPI/{id}
        [HttpGet("{id}")]
        public ActionResult<CustomerMasterModel> GetCustomerById(int id)
        {
            CustomerMasterModel customer = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("GetCustomerMasterById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        var row = dt.Rows[0];
                        customer = new CustomerMasterModel
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            CustCode = row["CustCode"].ToString(),
                            CustomerName = row["CustName"].ToString(),
                            ContactPerson = row["ContactPerson"].ToString(),
                            Branch = row["Branch"].ToString(),
                            BranchId = row["BranchId"] != DBNull.Value ? Convert.ToInt32(row["BranchId"]) : 0,
                            Address1 = row["Address1"].ToString(),
                            Address2 = row["Address2"].ToString(),
                            Country = row["Country"].ToString(),
                            State = row["State"].ToString(),
                            City = row["City"].ToString(),
                            PinCode = row["PinCode"] != DBNull.Value ? Convert.ToInt32(row["PinCode"]) : (int?)null,
                            EmailId = row["EmailID"].ToString(),
                            Mobile = row["Mobile"] != DBNull.Value ? Convert.ToDouble(row["Mobile"]) : (double?)null,
                            Telephone = row["Telephone"] != DBNull.Value ? Convert.ToDouble(row["Telephone"]) : (double?)null,
                            Fax = row["Fax"].ToString(),
                            Website = row["Website"].ToString(),
                            GSTIN = row["GSTIN"].ToString(),
                            Remarks = row["Remarks"].ToString(),
                            CountryId = row["CountryId"] != DBNull.Value ? Convert.ToInt32(row["CountryId"]) : (int?)null,
                            StateId = row["StateId"] != DBNull.Value ? Convert.ToInt32(row["StateId"]) : (int?)null,
                            CityId = row["CityId"] != DBNull.Value ? Convert.ToInt32(row["CityId"]) : (int?)null
                        };
                    }
                }
            }

            if (customer == null) return NotFound();
            return Ok(customer);
        }

        // POST: api/CustomerMasterAPI
        [HttpPost]
        public IActionResult CreateCustomer([FromBody] CustomerMasterModel model)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("InsertCustomer2", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustCode", model.CustCode);
                cmd.Parameters.AddWithValue("@CustName", model.CustomerName);
                cmd.Parameters.AddWithValue("@ContactPerson", model.ContactPerson);
                cmd.Parameters.AddWithValue("@BranchId", model.BranchId);
                cmd.Parameters.AddWithValue("@Address1", model.Address1);
                cmd.Parameters.AddWithValue("@Address2", model.Address2);
                cmd.Parameters.AddWithValue("@PinCode", model.PinCode);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailId);
                cmd.Parameters.AddWithValue("@Mobile", model.Mobile);
                cmd.Parameters.AddWithValue("@Telephone", model.Telephone);
                cmd.Parameters.AddWithValue("@Fax", model.Fax);
                cmd.Parameters.AddWithValue("@Website", model.Website);
                cmd.Parameters.AddWithValue("@GSTIN", model.GSTIN);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks);
                cmd.Parameters.AddWithValue("@CountryId", model.CountryId);
                cmd.Parameters.AddWithValue("@StateId", model.StateId);
                cmd.Parameters.AddWithValue("@CityId", model.CityId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Ok(new { message = "Customer created successfully" });
        }

        // PUT: api/CustomerMasterAPI/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateCustomer(int id, [FromBody] CustomerMasterModel model)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("UpdateCustomer", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@CustName", model.CustomerName);
                cmd.Parameters.AddWithValue("@ContactPerson", model.ContactPerson);
                cmd.Parameters.AddWithValue("@BranchId", model.BranchId);
                cmd.Parameters.AddWithValue("@Address1", model.Address1);
                cmd.Parameters.AddWithValue("@Address2", model.Address2);
                cmd.Parameters.AddWithValue("@PinCode", model.PinCode);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailId);
                cmd.Parameters.AddWithValue("@Mobile", model.Mobile);
                cmd.Parameters.AddWithValue("@Telephone", model.Telephone);
                cmd.Parameters.AddWithValue("@Fax", model.Fax);
                cmd.Parameters.AddWithValue("@Website", model.Website);
                cmd.Parameters.AddWithValue("@GSTIN", model.GSTIN);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks);
                cmd.Parameters.AddWithValue("@CountryId", model.CountryId);
                cmd.Parameters.AddWithValue("@StateId", model.StateId);
                cmd.Parameters.AddWithValue("@CityId", model.CityId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Ok(new { message = "Customer updated successfully" });
        }


        // GET: api/CustomerMasterAPI/countries
        [HttpGet("countries")]
        public ActionResult<List<SelectListItem>> GetCountries()
        {
            var countries = new List<SelectListItem>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("BindCountryMaster", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        countries.Add(new SelectListItem
                        {
                            Value = dr["CountryId"].ToString(),
                            Text = dr["CountryName"].ToString()
                        });
                    }
                }
            }
            return Ok(countries);
        }

        // GET: api/CustomerMasterAPI/states/{countryId}
        [HttpGet("states/{countryId}")]
        public ActionResult<List<SelectListItem>> GetStates(int countryId)
        {
            var states = new List<SelectListItem>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("BindStateMaster11", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CountryId", countryId);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        states.Add(new SelectListItem
                        {
                            Value = dr["StateId"].ToString(),
                            Text = dr["StateName"].ToString()
                        });
                    }
                }
            }
            return Ok(states);
        }

        // GET: api/CustomerMasterAPI/cities/{stateId}
        [HttpGet("cities/{stateId}")]
        public ActionResult<List<SelectListItem>> GetCities(int stateId)
        {
            var cities = new List<SelectListItem>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetCities", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StateId", stateId);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        cities.Add(new SelectListItem
                        {
                            Value = dr["CityId"].ToString(),
                            Text = dr["CityName"].ToString()
                        });
                    }
                }
            }
            return Ok(cities);
        }

        [HttpGet("branches")]
        public ActionResult<List<SelectListItem>> GetBranch()
        {
            List<SelectListItem> Branch = new List<SelectListItem>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("BindBranchMaster", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        Branch.Add(new SelectListItem
                        {
                            Value = row["BranchId"].ToString(),
                            Text = row["BranchName"].ToString()
                        });
                    }
                }
            }
            return Ok(Branch);
        }

        // GET: api/CustomerMasterAPI/nextcode
        [HttpGet("nextcode")]
        public ActionResult<object> GetNextCustomerCode()
        {
            string code = string.Empty;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetNextCustCode22", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    var result = cmd.ExecuteScalar();


                    if (result != null && !string.IsNullOrEmpty(result.ToString()))
                    {
                        code = result.ToString();
                    }
                    else
                    {
                        code = "SMCX001";
                    }
                }
            }

            return Ok(new { CustomerCode = code });
        }

    }
}