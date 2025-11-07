using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Infrastructure.Services;

public class PersonService : IPersonService
{
    private readonly IRepository<Person> _personRepository;

    public PersonService(IRepository<Person> personRepository)
    {
        _personRepository = personRepository;
    }

    public async Task<Person?> GetPersonByIdAsync(int id)
    {
        return await _personRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Person>> GetAllPersonsAsync()
    {
        return await _personRepository.GetAllAsync();
    }

    public async Task<Person> CreatePersonAsync(Person person)
    {
        if (person == null)
        {
            throw new ArgumentNullException(nameof(person));
        }
        if (string.IsNullOrWhiteSpace(person.FirstName))
        {
            throw new ArgumentException("First name cannot be null or empty.");
        }
        if (string.IsNullOrWhiteSpace(person.LastName))
        {
            throw new ArgumentException("Last name cannot be null or empty.");
        }
        await _personRepository.AddAsync(person);
        await _personRepository.SaveChangesAsync();
        return person;
    }

    public async Task UpdatePersonAsync(Person person)
    {
        if (person == null)
        {
            throw new ArgumentNullException(nameof(person));
        }
        await _personRepository.UpdateAsync(person);
        await _personRepository.SaveChangesAsync();
    }

    public async Task DeletePersonAsync(int id)
    {
        await _personRepository.DeleteAsync(id);
        await _personRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<Person>> GetPersonsByRoleAsync(PersonRole role)
    {
        var allPersons = await _personRepository.GetAllAsync();
        return allPersons.Where(p => p.Role == role);
    }
}