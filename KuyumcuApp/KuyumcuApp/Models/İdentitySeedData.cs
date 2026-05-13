using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace KuyumcuApp.Models
{
    
    public static class IdentitySeedData
    {
        private const string AdminPassword = "Yucel_Kuyumculuk_2006"; // Güçlü bir şifre kullanın
        private const string AdminUser = "Admin_Yucel"; // Admin kullanıcı adı

        public static async void IdentityTestUser(IApplicationBuilder app) // Uygulama başlatıldığında admin kullanıcısını oluşturmak için çağrılacak metot
        {
          var context = app.ApplicationServices.CreateScope().ServiceProvider.GetRequiredService<IdentityContext>(); // IdentityContext'i al

          if(context.Database.GetAppliedMigrations().Any()) // Veritabanı mevcut ve güncel mi kontrol et
            {
                context.Database.Migrate(); // Veritabanını güncelle
            }

            var UserManager = app.ApplicationServices.CreateScope().ServiceProvider.GetRequiredService<UserManager<IdentityUser>>(); // UserManager'ı al
        
            var user = await UserManager.FindByNameAsync(AdminUser); // Admin kullanıcısını bul

            if(user == null) // Eğer admin kullanıcısı yoksa oluştur
            {
            
               user = new IdentityUser // Yeni bir IdentityUser nesnesi oluştur
               {
                   UserName = AdminUser,
                   Email = "ahmetfurkan@hotmail.com",
                   PhoneNumber = "0123456789"
               };

               await UserManager.CreateAsync(user, AdminPassword); // Kullanıcıyı oluştur ve şifreyi ata
            }
        }
    }
}