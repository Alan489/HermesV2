namespace Hermes2.Apollo
{
 public class Unit
 {
  public string unit { get; set; } = "";
  public string status { get; set; } = "";
  public DateTime update_ts { get; set; } = DateTime.MinValue;
  public string role { get; set; } = "";
  public string type { get; set; } = "";
  public string personnel { get; set; } = "";
  public Incident? incident { get; set; } = null;
 }
}
