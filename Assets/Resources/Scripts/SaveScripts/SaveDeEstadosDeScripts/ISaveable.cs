// Esta interface define um contrato para qualquer objeto que precise de guardar e restaurar o seu estado
public interface ISaveable
{
    // Método que deve devolver os dados atuais do objeto num formato serializável (por exemplo, um objeto com valores de posição, booleans, etc.)
    object CaptureState();

    // Método que recebe os dados previamente guardados e aplica-os ao objeto, restaurando o seu estado
    void RestoreState(object state);
}
