using Application.Contracts;
using Application.Contracts.Repositories;
using Application.Contracts;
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
        public ISqlUtility SqlUtility { get; private set; }

        public ApplicationUnitOfWork(ApplicationDbContext context, IProductRepository productRepository, ICategoryRepository categoryRepository, ISqlUtility sqlUtility) 
            : base(context)
        {
            ProductRepository = productRepository;
            CategoryRepository = categoryRepository;
            SqlUtility = sqlUtility;
        }
    }
}
