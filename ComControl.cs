using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hermes2
{
 public class ComControl : IDisposable
 {

  private string _comPort;
  private SerialPort _port;
  public bool transmitting = false;
  public ComControl(string port)
  {
   _comPort = port;
   _port = new SerialPort(port);
   _port.BaudRate = 115200;
   _port.Open();
  }

  public void pressPTT()
  {
   transmitting = true;
   _port.Write("1");
  }

  public void releasePTT()
  {
   transmitting = false;
   _port.Write("0");
  }

  public void Dispose()
  {
   _port.Close();
   _port.Dispose();
  }
 }
}
