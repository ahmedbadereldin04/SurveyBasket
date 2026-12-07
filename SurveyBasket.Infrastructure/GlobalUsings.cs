global using Hangfire;
global using MailKit;
global using MailKit.Net.Smtp;
global using MailKit.Security;
global using Mapster;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.AspNetCore.Http;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using Microsoft.AspNetCore.Identity.UI.Services;
global using Microsoft.AspNetCore.WebUtilities;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Infrastructure;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using Microsoft.EntityFrameworkCore.Migrations;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Options;
global using Microsoft.IdentityModel.Tokens;
global using MimeKit;
global using SurveyBasket.Application.Common.Consts;
global using SurveyBasket.Application.Common.Errors;
global using SurveyBasket.Application.Common.Interfaces;
global using SurveyBasket.Application.Common.Results;
global using SurveyBasket.Application.Contracts.Authentication;
global using SurveyBasket.Application.Contracts.Roles;
global using SurveyBasket.Application.Contracts.Users;
global using SurveyBasket.Application.Interfaces;
global using SurveyBasket.Domain.Entities;
global using SurveyBasket.Infrastructure.Common.Consts;
global using SurveyBasket.Infrastructure.Helpers;
global using SurveyBasket.Infrastructure.Options;
global using SurveyBasket.Infrastructure.Persistence;
global using SurveyBasket.Infrastructure.Services;

global using System.ComponentModel.DataAnnotations;
global using System.IdentityModel.Tokens.Jwt;
global using System.Reflection;
global using System.Security.Claims;
global using System.Security.Cryptography;
global using System.Text;
global using System.Text.Json;



