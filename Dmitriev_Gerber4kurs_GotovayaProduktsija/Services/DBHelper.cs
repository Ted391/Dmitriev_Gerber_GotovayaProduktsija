using Dmitriev_Gerber4kurs_GotovayaProduktsija.Model;

namespace Dmitriev_Gerber4kurs_GotovayaProduktsija.Services
{
    internal class DBHelper
    {
        private static Dmitriev_Gerber_PR9GotovProdEntities _context;
        public static Dmitriev_Gerber_PR9GotovProdEntities GetContext()
        {
            if (_context == null)
            {
                _context = new Dmitriev_Gerber_PR9GotovProdEntities();
            }
            return _context;
        }
    }
}
