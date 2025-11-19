using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyFlutterAPI.BDConnection;
using MyFlutterAPI.IServiceuser;
using MyFlutterAPI.Model;
using System.Data;

namespace MyFlutterAPI.Serviceuser
{
    public class UserService: IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<int> RegisterUserAsync(Registration model)
        {
            int newUserId = 0;

            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SP_InsertRegistration";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@FullName", model.FullName));
                cmd.Parameters.Add(new SqlParameter("@Email", model.Email));
                cmd.Parameters.Add(new SqlParameter("@Mobile", model.Mobile));
                cmd.Parameters.Add(new SqlParameter("@Address", model.Address));
                cmd.Parameters.Add(new SqlParameter("@Latitude", model.Latitude));
                cmd.Parameters.Add(new SqlParameter("@Longitude", model.Longitude));
                cmd.Parameters.Add(new SqlParameter("@PasswordHash", model.PasswordHash));
                cmd.Parameters.Add(new SqlParameter("@OTP", model.OTP));

                var result = await cmd.ExecuteScalarAsync();  // SCOPE_IDENTITY()

                if (result != null)
                    newUserId = Convert.ToInt32(result);
            }

            return newUserId;   
        }


        public async Task<(string message, int status)> AddToCartAsync(AddToCartModel model)
        {
            var userId = new SqlParameter("@UserId", model.UserId);
            var productId = new SqlParameter("@ProductId", model.ProductId);
            var quantity = new SqlParameter("@Quantity", model.Quantity);

            var message = new SqlParameter("@Message", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };

            var status = new SqlParameter("@Status", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC SP_AddToCart @UserId, @ProductId, @Quantity, @Message OUTPUT, @Status OUTPUT",
                userId, productId, quantity, message, status
            );

            return (message.Value.ToString(), (int)status.Value);
        }




    }

}
