public class Periodo
{
    public string HumanizarData(DateTime dataPresente, DateTime dataPassado)
    {
        var diff = (dataPresente - dataPassado).Seconds;
        var diffMinuto = (dataPresente - dataPassado).Minutes;
        var diffHora = (dataPresente - dataPassado).Hours;

        if (diffMinuto == 0)
        {
            if (diff == 0)
                return "Agora mesmo";

            else if (diff == 1)
                return "Há um segundo";

            else
                return $"Há {diff} segundos";
        }

        else if (diffMinuto == 1)
        {
            if (diff == 0)
                return "Há um minuto";

            else if (diff == 1)
                return $"Há um minuto e um segundo";


            else
                return $"Há um minuto e {diff} segundos";

        }

        else
        {
            if (diff == 0)
                return $"Há {diffMinuto} minutos";

            else if (diff == 1)
                return $"Há {diffMinuto} minutos e um segundo";

            else
                return $"Há {diffMinuto} minutos e {diff} segundos";

        }

        // if (diffHora == 1)
        //     return "Há uma hora";

        // else if (diffHora > 1 && diffHora < 24)
        //     return $"Há {diffHora} horas";      



    }
}