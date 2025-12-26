using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace MyApi.DAL.DTO.Response
{
    public class LoginResponse 
    {
            public bool IsSuccess { get; set; }         
    public string? Message { get; set; }         
    public IEnumerable<string>? Errors { get; set; } 
    public string? UserId { get; set; } 
    public string? AccessToken { get; set; }
        
    }
}