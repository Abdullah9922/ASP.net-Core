using Application.Contracts;
using Application.Contracts.Repositories;
using Infrastucture.Data;
using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public class ApplicationUnitOfWork : UnitOfWork, IApplicationUnitOfWork
    {
        public IProductRepository ProductRepository { get; private set; }
        public ICategoryRepository CategoryRepository {  get; private set; }

        public ApplicationUnitOfWork(ApplicationDbContext context, IProductRepository productRepository, ICategoryRepository categoryRepository) 
            : base(context)
        {
            ProductRepository = productRepository;
            CategoryRepository = categoryRepository;
        }
    }
}
