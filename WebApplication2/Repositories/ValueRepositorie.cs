using WebApplication2.Models;

namespace WebApplication2.Repositories
{
    public class ValueRepositorie
    {
        private readonly List<Values> values = new();
        private int _nextId = 1;

        public IEnumerable<Values> GetAll()
        {
            return values;
        }

        public Values? Get(int id) =>
            values.FirstOrDefault(item => item.ID == id);

        public Values Create(Values item)
        {
            item.ID = _nextId++;
            values.Add(item);
            return item;
        }


        public bool Update(int id, Values item)
        {
            var existingItem = Get(id);
            if (existingItem != null)
                return false;
            existingItem?.Title = item.Title;
            existingItem?.IsComplete = item.IsComplete;

            return true;
        }


        public bool Delete(int id)
        {
            var item = Get(id);
            if (item == null)
                return false;

            values.Remove(item);
            return true;

        }
    }
}
