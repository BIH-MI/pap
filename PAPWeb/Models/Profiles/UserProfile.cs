// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using AutoMapper;
using PAP.Domain.Models.Identity;
using PAP.Web.Models.ViewModels.Tenant;
using PAP.Web.Models.ViewModels.User;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Models.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<ApplicationUser, EditUserViewModel>()

                // .ConstructUsing( m => m.UserRole )
                .ForMember(dest => dest.FirstName, opt => opt.Ignore())
                .ForMember(dest => dest.LastName, opt => opt.Ignore())
                .ForMember(dest => dest.AcademicTitle, opt => opt.Ignore())
                .ForMember(dest => dest.LockoutPermanent, opt => opt.MapFrom((src, dest) => src.IsLockedOutPermanent))
                ;

            CreateMap<EditUserViewModel, ApplicationUser>()
                .ForMember(dest => dest.IsLockedOutPermanent, opt => opt.MapFrom(src => src.LockoutPermanent))
                .ForMember(dest => dest.LockoutEnd, opt => opt.MapFrom(src => src.LockoutEnd))

                .ForMember(dest => dest.ADUserName, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.LastActivityDate, opt => opt.Ignore())
                .ForMember(dest => dest.LastLoginDate, opt => opt.Ignore())
                .ForMember(dest => dest.LastPasswordChangedDate, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordQuestion, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordAnswer, opt => opt.Ignore())
                .ForMember(dest => dest.UserRoleTenants, opt => opt.Ignore())
                .ForMember(dest => dest.ADUserName, opt => opt.Ignore())
                .ForMember(dest => dest.PreviousUserPasswords, opt => opt.Ignore())
                .ForMember(dest => dest.UserName, opt => opt.Ignore())
                .ForMember(dest => dest.Claims, opt => opt.Ignore())
                .ForMember(dest => dest.Logins, opt => opt.Ignore())
                .ForMember(dest => dest.Tokens, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedUserName, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedEmail, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.SecurityStamp, opt => opt.Ignore())
                .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
                .ForMember(dest => dest.PhoneNumber, opt => opt.Ignore())
                .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.Ignore())
                .ForMember(dest => dest.TwoFactorMethod, opt => opt.Ignore())
                ;

            CreateMap<ApplicationUser, UserDetailsViewModel>()
                .ForMember(dest => dest.FirstName, opt => opt.Ignore())
                .ForMember(dest => dest.LastName, opt => opt.Ignore())
                .ForMember(dest => dest.AcademicTitle, opt => opt.Ignore())
                .ForMember(dest => dest.Tenants, opt => opt.Ignore())
                .ForMember(dest => dest.LockoutPermanent, opt => opt.MapFrom((src, dest) => src.IsLockedOutPermanent))
                ;

            CreateMap<ApplicationUser, UserViewModel>()
                .ForMember(dest => dest.UserRoleTenants, opt => opt.MapFrom(src =>
                    src.UserRoleTenants
                        .GroupBy(r => r.Tenant.Name)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(r => r.Role.Name).Distinct().ToArray()
                        )
                ))
                .ForMember(dest => dest.IsLockedOutPermanent, opt => opt.MapFrom(src => src.IsLockedOutPermanent))
                ;

            CreateMap<ApplicationRole, RoleViewModel>()
                .ForMember(dest => dest.RolePermissions, opt => opt.MapFrom(src => src.RoleClaims
                .Where(c => c.ClaimType!.Equals(PAPClaimTypes.Permission)).OrderBy(o => o.ClaimValue)
                .Select(r => r.ClaimValue)));

            CreateMap<ApplicationRole, EditRoleViewModel>().ReverseMap();

            CreateMap<ApplicationTenant, EditTenantViewModel>().ReverseMap();

            // CreateMap<ApplicationTenant, ManageUserTenantViewModel>()
            //    .ForMember(dest => dest.UserTenants, opt => opt.MapFrom((src, d) => d.UserTenants.Add( src.UserRoles.Select(r => r.Role.Name)))
            //    ;

            // CreateMap<ApplicationTenant, UserTenantsViewModel>()
            //    .ForMember(dest => dest.TenantName, opt => opt.MapFrom(src => src.Name))
            //    ;

            // CreateMap<ApplicationUserRole, UserRolesViewModel>()
            //      //.ConstructUsing(m =>
            //      //{
            //      //    m.Role.
            //      //})

            // .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Name))
            //    .ForMember(dest => dest.Selected, opt => opt.Ignore());

            // CreateMap<ApplicationUser, ManageUserRoleViewModel>().
            //     ForMember(dest => dest.UserRoles, opt => opt.MapFrom(src => src.UserRoles))
            //     .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));
        }
    }
}