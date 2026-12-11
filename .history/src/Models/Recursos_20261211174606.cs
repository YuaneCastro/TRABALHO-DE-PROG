public class Recursos
{
    private int _energia;
    private int _agua;
    private int _metal;

    public Recursos()
    {
        _energia = 3;
        _agua = 2;
        _metal = 6;
    }

    public int RetornarEnergia()
    {
        return _energia;
    }

    public int RetornarAgua()
    {
        return _agua;
    }

    public int RetornarMetal()
    {
        return _metal;
    }

    public bool TemSuficiente(int energia, int agua, int metal)
    {
        // SE A ENERGIA QUE TENHO FOR MENOR DA QUE PRECISO
        if (_energia < energia)
        {
            return false;
        }
        // SE A AGUA QUE TENHO FOR MENOR DA QUE PRECISO
        if (_agua < agua)
        {
            return false;
        }
        // SE O METAL QUE TENHO FOR MENOR DO QUE PRECISO
        if (_metal < metal)
        {
            return false;
        }
        // SE FOR SUFICINETE PARA TODOS OS RECURSOS, RETORNA TRUE
        return true;
    }

    public void Gastar(int energia, int agua, int metal)
    {
        _energia = _energia - energia;
        _agua = _agua - agua;
        _metal = _metal - metal;
    }

    public void Adicionar(int energia, int agua, int metal)
    {
        _energia = _energia + energia;
        _agua = _agua + agua;
        _metal = _metal + metal;
    }
}
