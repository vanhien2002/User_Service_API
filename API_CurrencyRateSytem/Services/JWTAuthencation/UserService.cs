using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Models.DBContextModel;
using API_CurrencyRateSytem.Repositories.Interfaces;

namespace API_CurrencyRateSytem.Services.JWTAuthencation
{
	public class UserService : IUserService
	{
		private readonly IUserRepository userRepository;
		private readonly IValidatePasswordService validatePasswordService;
		public UserService(IUserRepository userRepository, IValidatePasswordService validatePassword)
		{
			this.userRepository = userRepository;
			this.validatePasswordService = validatePassword;
		}
		public async Task<ServiceResult<User>> Add(string userName, string passWord)
		{
			if (String.IsNullOrEmpty(userName) || String.IsNullOrEmpty(passWord))
			{
				return new ServiceResult<User> { Success = false, Messagese = "User Name hoặc passWord không được để trống." };
			}
			var isContain = await userRepository.CheckIsContainByUserName(userName);
			if (isContain == false)
			{
				var user = new User
				{
					UserName = userName,
					PassWord = validatePasswordService.GeneratePassword(passWord)
				};
				await userRepository.Add(user);
				user.PassWord = passWord;
				return new ServiceResult<User> { Success = true, Messagese = "Add user thành công", Data = user };
			}
			return new ServiceResult<User> { Success = false, Messagese = "User đã tồn tại" };
		}
	}
}
