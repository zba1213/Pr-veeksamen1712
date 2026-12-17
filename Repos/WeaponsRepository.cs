using prøveeksamennnn1.model;


namespace prøveeksamennnn1.Repos
{

    public class WeaponsRepository
    {
        private readonly List<Weapon> _weapons = new();
        private int _nextId = 1;
        public WeaponsRepository()
        {
            Add(new Weapon { Name = "Excalibur", Damage = 100, Range = 2 });
            Add(new Weapon { Name = "Longbow", Damage = 45, Range = 145 });
            Add(new Weapon { Name = "Dagger", Damage = 20, Range = 1 });
            Add(new Weapon { Name = "Crossbow", Damage = 60, Range = 100 });
            Add(new Weapon { Name = "Warhammer", Damage = 80, Range = 3 });
        }

        public List<Weapon> GetAll()
        {
            return _weapons.ToList();
        }

        public Weapon? GetById(int id)
        {
            return _weapons.Find(weapon => weapon.Id == id);
        }

        public Weapon Add(Weapon weapon)
        {
            weapon.Id = _nextId++;
            _weapons.Add(weapon);
            return weapon;
        }

        public Weapon? Update(int id, Weapon updatedWeapon)
        {
            Weapon? weapon = GetById(id);

            if (weapon != null)
            {
                weapon.Name = updatedWeapon.Name;
                weapon.Damage = updatedWeapon.Damage;
                weapon.Range = updatedWeapon.Range;
            }

            return weapon;
        }
        public Weapon? Delete(int id)
        {
            Weapon? weapon = GetById(id);

            if (weapon != null)
            {
                _weapons.Remove(weapon);
            }

            return weapon;
        }
    }




}
