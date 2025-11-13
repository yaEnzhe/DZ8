

using dz8.Enums;

namespace dz8.Classes
{
    internal class Person
    {
        public string name;
        public PersonRole role;

        public Person(string name, PersonRole role)
        {
            this.name = name;
            this.role = role;
        }
    }
}
