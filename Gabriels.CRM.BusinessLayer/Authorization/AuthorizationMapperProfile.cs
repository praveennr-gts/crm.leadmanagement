using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	public class AuthorizationMapperProfile : Profile
	{
		public AuthorizationMapperProfile()
		{
			CreateMap<PermissionInfo, Permission>();
			CreateMap<RoleInfo, Role>();
			CreateMap<ContextInfo, Context>().ForMember(dst => dst.Permissions, map => map.ResolveUsing(src =>
			{
				var permissionsHashSet = new HashSet<string>();

				if (src.Roles != null)
				{
					foreach (var role in src.Roles)
					{
						if (role.Permissions != null)
						{
							foreach (var permission in role.Permissions)
							{
								permissionsHashSet.Add(permission.Key);
							}
						}
					}
				}

				return permissionsHashSet;
			}));
		}
	}
}
