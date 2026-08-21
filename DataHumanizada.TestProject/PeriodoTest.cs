namespace DataHumanizada.TestProject;

[TestClass]
public class PeriodoTest
{
    [TestMethod]
    public void Deve_Retornar_Agora_Mesmo()
    {
        var dataPassado = DateTime.Now;
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Agora mesmo", resultado);
    }    

    [TestMethod]
    public void Deve_Retornar_Um_Segundo()
    {
        var dataPassado = DateTime.Now.AddSeconds(-1);
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há um segundo", resultado);
    }    

    [TestMethod]
    public void Deve_Retornar_Mais_De_Um_Segundo()
    {
        var dataPassado = DateTime.Now.AddSeconds(-22);
        var dataPresente = DateTime.Now;        
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há 22 segundos", resultado);
    }

    [TestMethod]
    public void Deve_Retornar_Um_Minuto()
    {
        var dataPassado = DateTime.Now.AddMinutes(-1);
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há um minuto", resultado);
    }

    [TestMethod]
    public void Deve_Retornar_Um_Minuto_E_Um_Segundo()
    {
        var dataPassado = DateTime.Now.AddMinutes(-1).AddSeconds(-1);
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há um minuto e um segundo", resultado);
    }

    [TestMethod]
    public void Deve_Retornar_Um_Minuto_E_Segundos()
    {
        var dataPassado = DateTime.Now.AddMinutes(-1).AddSeconds(-23);
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há um minuto e 23 segundos", resultado);
    }

    [TestMethod]
    public void Deve_Retornar_Mais_De_Um_Minuto()
    {
        var dataPassado = DateTime.Now.AddMinutes(-13);
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há 13 minutos", resultado);
    }

    [TestMethod]
    public void Deve_Retornar_Mais_De_Um_Minuto_E_Um_Segundo()
    {
        var dataPassado = DateTime.Now.AddMinutes(-13).AddSeconds(-1);
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há 13 minutos e um segundo", resultado);
    }

    [TestMethod]
    public void Deve_Retornar_Mais_De_Um_Minuto_E_Segundos()
    {
        var dataPassado = DateTime.Now.AddMinutes(-13).AddSeconds(-25);
        var dataPresente = DateTime.Now;
        var p = new Periodo();
        var resultado = p.HumanizarData(dataPresente, dataPassado);
        Assert.AreEqual("Há 13 minutos e 25 segundos", resultado);
    }

    // [TestMethod]
    // public void Deve_Retornar_Uma_Hora()
    // {
    //     var dataPassado = DateTime.Now.AddHours(-1);
    //     var dataPresente = DateTime.Now;
    //     var p = new Periodo();
    //     var resultado = p.HumanizarData(dataPresente, dataPassado);
    //     Assert.AreEqual("Há uma hora", resultado);
    // }

    // [TestMethod]
    // public void Deve_Retornar_Mais_De_Uma_Hora()
    // {
    //     var dataPassado = DateTime.Now.AddHours(-15);
    //     var dataPresente = DateTime.Now;
    //     var p = new Periodo();
    //     var resultado = p.HumanizarData(dataPresente, dataPassado);
    //     Assert.AreEqual("Há 15 horas", resultado);
    // }


}