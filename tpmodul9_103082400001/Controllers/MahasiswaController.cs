using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class MahasiswaController : ControllerBase
{
    private static List<Mahasiswa> data = new List<Mahasiswa>
    {
        new Mahasiswa { Nama = "Miratun Nisa", Nim = "103082400001" },
        new Mahasiswa { Nama = "debby", Nim = "123" },
        new Mahasiswa { Nama = "amanda", Nim = "456" },
         new Mahasiswa { Nama = " alvan", Nim = "456" }
    };

    [HttpGet]
    public ActionResult<List<Mahasiswa>> Get()
    {
        return data;
    }

  
    [HttpGet("{index}")]
    public ActionResult<Mahasiswa> GetByIndex(int index)
    {
        return data[index];
    }

    [HttpPost]
    public ActionResult Post(Mahasiswa mhs)
    {
        data.Add(mhs);
        return Ok();
    }

    [HttpDelete("{index}")]
    public ActionResult Delete(int index)
    {
        data.RemoveAt(index);
        return Ok();
    }
}