using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Core.Interfaces;

public interface IPersonService
{
    Task<Person?> GetPersonByIdAsync(int id);
    Task<IEnumerable<Person>> GetAllPersonsAsync();
    Task<Person> CreatePersonAsync(Person person);
    Task UpdatePersonAsync(Person person);
    Task DeletePersonAsync(int id);
    Task<IEnumerable<Person>> GetPersonsByRoleAsync(PersonRole role);
}