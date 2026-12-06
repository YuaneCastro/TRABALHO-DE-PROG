public class Modulo{
    private char _tipo;
    private int _numeroDono;

    public Modulo(char tipo, int Dono){
        _tipo=tipo;
        _numeroDono=Dono;
    }
    public char RetornarTipo(){
        return _tipo;
    }
    public int RetornarnumeroDono(){
        return _numeroDono;
    }
}