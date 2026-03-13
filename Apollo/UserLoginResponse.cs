using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hermes2.Apollo
{
 public class UserLoginResponse
 {
  public UserSession? session { get; set; }
  public bool successful { get; set; }
  public string? errorMessage { get; set; }
 }
}
