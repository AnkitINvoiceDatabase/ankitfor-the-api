using MyFlutterAPI.BDConnection;
using MyFlutterAPI.IServiceuser;

namespace MyFlutterAPI.Serviceuser
{
    public class AdminService: IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }




    }
}
