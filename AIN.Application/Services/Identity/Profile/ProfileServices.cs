using AIN.Core.Contracts.Services.Attachments;
using AIN.Core.Contracts.Services.Identity;
using AIN.Core.Contracts.Services.Identity.Profile;
using AIN.Core.DTOs.Identity.profile;
using AIN.Core.Entities.Identity;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AIN.Application.Services.Identity.Profile
{
    public class ProfileServices : IProfileServices
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAttachmentServices _attachmentServices;
        private readonly IMailSettingsServices _mailSettingsServices;
        private readonly IMapper _mapper;

        public ProfileServices(UserManager<ApplicationUser> userManager,
            IAttachmentServices attachmentServices,
            IMailSettingsServices mailSettingsServices,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper)
        {
            _userManager = userManager;
           _attachmentServices = attachmentServices;
            _mailSettingsServices = mailSettingsServices;
            _mapper = mapper;
        }

        #region Update Profile

        public async Task<AuthResult> UpdateProfileAsync(string? userId, UpdateProfileDto updateProfileDto)
        {
            if (userId.IsNullOrEmpty())
                return null!;

            // Get user from database
            var user = await _userManager.FindByIdAsync(userId!);

            if (user is null)
                return AuthResult.Fail(message: "User not found");

            // Update the display name
            if (!string.IsNullOrWhiteSpace(updateProfileDto.DisplayName))
                user.DisplayName = updateProfileDto.DisplayName;

            // Update phone number
            if (!string.IsNullOrEmpty(updateProfileDto.PhoneNumber) && updateProfileDto.PhoneNumber != user.PhoneNumber)
            {
                var phoneExists = await _userManager.Users.AnyAsync(u => u.PhoneNumber == updateProfileDto.PhoneNumber);

                if (phoneExists)
                    return AuthResult.Fail(message: "Phone number already in use");

                user.PhoneNumber = updateProfileDto.PhoneNumber;
            }

            // Update profile photo if a new one is provided
            if (updateProfileDto.ProfilePhoto != null)
            {
                // Store the old photo path before uploading a new one
                var oldPhoto = user.ProfilePhotoUrl;

                // Upload the new profile photo
                var newPhotoUrl = await _attachmentServices.UploadAsync(updateProfileDto.ProfilePhoto, "UserPhotos");

                if (newPhotoUrl == null)
                    return AuthResult.Fail(message: "Profile photo upload failed");

                // Update the user entity with the new photo URL
                user.ProfilePhotoUrl = newPhotoUrl;

                // Delete the old photo from the server after successful upload
                if (!string.IsNullOrEmpty(oldPhoto))
                    _attachmentServices.Delete(oldPhoto);

            }

            // Save all changes to the database
            var result = await _userManager.UpdateAsync(user);

            // Handle any errors from updating the user
            if (!result.Succeeded)
                return AuthResult.Fail(errors: result.Errors.ToDictionary(e => e.Code, e => e.Description));

            return AuthResult.Success();
        }

        #endregion

        #region User Profile

        public async Task<ProfileToReturnDto> GetMyProfile(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return null!;

            var profileDto = _mapper.Map<ProfileToReturnDto>(user);

            return profileDto;
        } 

        #endregion

    }
}
