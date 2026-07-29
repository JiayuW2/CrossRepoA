using System.Collections.Generic;
using CrossRepoB;

namespace CrossRepoA.Services
{
    /// <summary>
    /// Top-of-stack service. By design, this project only references
    /// CrossRepoB — it never names a type from CrossRepoC or CrossRepoD.
    /// All access to the deeper layers goes through <see cref="BookFacade"/>,
    /// which exposes B-owned DTOs only.
    ///
    /// Dependency graph:
    ///   CrossRepoA -> CrossRepoB
    ///                 CrossRepoB -> CrossRepoC
    ///                 CrossRepoB -> CrossRepoD
    ///                 CrossRepoC -> CrossRepoD
    /// </summary>
    public class BookService
    {
        private readonly BookFacade _facade;

        public BookService() : this(new BookFacade()) { }

        public BookService(BookFacade facade)
        {
            _facade = facade;
        }

        public string WhoAmI()
        {
            return _facade.WhoAmI();
        }

        public BookSummary AddBook(string name, string author, string isbn, decimal price, int quantity)
        {
            return _facade.AddBook(name, author, isbn, price, quantity);
        }

        public IEnumerable<BookSummary> FindBooks(string nameContains = null, string authorContains = null, bool lowStockOnly = false)
        {
            return _facade.FindBooks(nameContains, authorContains, lowStockOnly);
        }

        public void Sell(int bookId, int quantity)
        {
            _facade.Sell(bookId, quantity);
        }

        public int InventoryCount()
        {
            return _facade.InventoryCount();
        }
    }
}
