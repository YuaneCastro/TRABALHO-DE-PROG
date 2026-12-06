public class Recursos{
    private int _energia;
    private int _agua;
    private int _metal;
    public Recursos()
    {
        _energia = 3;
        _agua = 2;
        _metal = 6;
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