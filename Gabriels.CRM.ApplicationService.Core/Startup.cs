using System;
using Gabriels.CRM.ModuleContainer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Reflection;
using Gabriels.CRM.ApplicationService.Core.Modules;
using Module = Autofac.Module;
using Autofac.Extensions.DependencyInjection;
using Newtonsoft.Json.Serialization;

namespace Gabriels.CRM.ApplicationService.Core
{
	public class Startup
	{
		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public IConfiguration Configuration { get; }

		// This method gets called by the runtime. Use this method to add services to the container.
		public IServiceProvider ConfigureServices(IServiceCollection services)
		{
			services
				.AddMvc(opt =>
						{
							//opt.Filters.Add(new ProducesAttribute("application/xml"));
						})
				.AddJsonOptions(opt =>
				{
					opt.SerializerSettings.ContractResolver = new DefaultContractResolver { NamingStrategy = new DefaultNamingStrategy() };
				})
				.AddXmlSerializerFormatters().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

			var container = Container.Initialize(new List<Module> { new CoreModule() },
				builder =>
				{
					builder.Populate(services);

					//// Register your Web API controllers.
					//builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

					//// OPTIONAL: Register the Autofac filter provider.
					//builder.RegisterWebApiFilterProvider(config);

					//// OPTIONAL: Register the Autofac model binder provider.
					//builder.RegisterWebApiModelBinderProvider();
				});
			return new AutofacServiceProvider(container);
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IHostingEnvironment env)
		{
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}
			else
			{
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseMvc();
		}
	}
}
