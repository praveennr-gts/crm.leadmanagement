using System.Collections.Generic;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	public class AuthorizationMapperProfile : Profile
	{
		public AuthorizationMapperProfile()
		{
			CreateMap<PermissionInfo, Permission>();

			CreateMap<RoleInfo, Role>();

			CreateMap<ContextAccountInfo, ContextAccount>();

			CreateMap<ContextInfo, Context>()
				.ForMember(dst => dst.Permissions, map => map.MapFrom(
					(src, dest, result) =>
					{
						var permissionsHashSet = new HashSet<string>();

						if (src.Roles == null) return permissionsHashSet;

						foreach (var role in src.Roles)
						{
							if (role.Permissions == null) continue;

							foreach (var permission in role.Permissions)
							{
								permissionsHashSet.Add(permission.Key);
							}
						}

						return permissionsHashSet;
					}));

			CreateMap<ViewInfo, View>()
				.ForMember(dst => dst.PermissionKeys, map => map.MapFrom(
					(src, dest, result) =>
					{
						var permissionKeys = new List<string>();

						if (src.Permissions == null) return permissionKeys;

						foreach (var permission in src.Permissions)
						{
							permissionKeys.Add(permission.Key);
						}

						return permissionKeys;
					}));
		}
	}
}
