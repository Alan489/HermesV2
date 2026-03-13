namespace Hermes2.Apollo
{
 public class UserSession
 {
  public int Id { get; set; }
  public string Username { get; set; }
  public string Name { get; set; }
  public string sysName { get; set; }
  public int AccessLevel { get; set; }
  public Token token { get; set; }
  public string signature { get; set; }
  public bool isMDT { get; set; } = false;
  public string? unitAssignment { get; set; }
  public double sysLat { get; set; }
  public double sysLon { get; set; }
  public int sysZoom { get; set; }

  public void sign(string signature)
  {
   string str = "{" + Id + "}";
   str += " " + Username + " " + sysName + " " + token.hash;
   str += signature;
   this.signature = Crypt.getHash(str);
  }

  public bool verifysignature(string signature)
  {
   string str = "{" + Id + "}";
   str += " " + Username + " " + sysName + " " + token.hash;
   str += signature;
   str = Crypt.getHash(str);

   return str == this.signature;
  }

 }
}
