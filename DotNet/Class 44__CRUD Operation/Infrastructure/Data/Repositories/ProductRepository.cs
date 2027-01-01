using Application.Contracts.Repositories;
using Domain.Contracts;
using Domain.Entities;
using Infrastucture.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data.Repositories
{
    public class ProductRepository : Repository<Product,Guid>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context): base(context) { }
    }
}
