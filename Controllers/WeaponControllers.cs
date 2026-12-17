using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prøveeksamennnn1.model;
using prøveeksamennnn1.Repos;


namespace prøveeksamennnn1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeaponControllers : ControllerBase
    {
        private readonly WeaponsRepository _repository;

        public WeaponControllers(WeaponsRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<List<Weapon>> GetAll()
        {
            return Ok(_repository.GetAll());
        }
        [HttpGet("{id}")]
        public ActionResult<Weapon> GetById(int id)
        {
            Weapon? weapon = _repository.GetById(id);

            if (weapon == null)
                return NotFound();

            return Ok(weapon);
        }
        [HttpPost]
        public ActionResult<Weapon> Add(Weapon weapon)
        {
            Weapon added = _repository.Add(weapon);

            return CreatedAtAction(
                nameof(GetById),
                new { id = added.Id },
                added);
        }
        [HttpDelete("{id}")]
        public ActionResult<Weapon> Delete(int id)
        {
            Weapon? deleted = _repository.Delete(id);

            if (deleted == null)
                return NotFound();

            return Ok(deleted);
        }

    }
}

