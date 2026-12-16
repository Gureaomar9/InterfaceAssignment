// Defines a contract for types that can quit or exit a role/session.
public interface IQuittable
{
    // Declares a void method named Quit() taking no parameters; implementing classes must define its behavior.
    void Quit();
}