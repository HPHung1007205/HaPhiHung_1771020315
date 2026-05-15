using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo
{
    internal class ToDoService
    {
        private readonly TodoRepository _repository = new();
        public List<Todo> GetAllToDo()=> _repository.GetAll;
        public Todo AddToDo(string title) => _repository.Add(title);
        public bool UpdateToDo(int id, string title) => _repository.Update(id, title);
        public bool RemoveToDo(int id) => _repository.Delete(id);
        public bool ToggleToDo(int id) => _repository.Delete(id);
    }
}
