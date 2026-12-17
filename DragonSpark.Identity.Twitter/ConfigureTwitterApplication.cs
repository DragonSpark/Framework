using AspNet.Security.OAuth.Twitter;
using DragonSpark.Application.AspNet.Security.Identity.Claims.Actions;
using DragonSpark.Composition;
using DragonSpark.Model.Commands;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DragonSpark.Identity.Twitter;

sealed class ConfigureTwitterApplication : ICommand<AuthenticationBuilder>
{
	readonly IClaimAction                         _action;
	readonly Action<TwitterAuthenticationOptions> _configure;
	readonly string                               _name;

	public ConfigureTwitterApplication(IClaimAction action, Action<TwitterAuthenticationOptions> configure)
		: this(action, configure, TwitterAlternateName.Default) {}

	public ConfigureTwitterApplication(IClaimAction action, Action<TwitterAuthenticationOptions> configure, string name)
	{
		_action    = action;
		_configure = configure;
		_name      = name;
	}

	public void Execute(AuthenticationBuilder parameter)
	{
		parameter.AddTwitter(_name, _name, _ => {})
		         .Services.Register<TwitterApplicationSettings>()
		         .AddOptions<TwitterAuthenticationOptions>(_name)
		         .Configure<TwitterApplicationSettings>((options, settings) =>
		                                                {
			                                                options.ClientId     = settings.Key;
			                                                options.ClientSecret = settings.Secret;

			                                                _action.Execute(options.ClaimActions);
			                                                _configure(options);
		                                                });

		parameter.Services.AddSingleton<IPostConfigureOptions<TwitterAuthenticationOptions>,
			PostConfigureAuthenticationOptions>();
	}
}