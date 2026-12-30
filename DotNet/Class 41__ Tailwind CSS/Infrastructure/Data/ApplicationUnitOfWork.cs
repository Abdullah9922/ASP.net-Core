using Application.Contracts;
using Application.Contracts.Repositories;
using Demo.Application.Contracts;
using Demo.Infrastructure.Data;
using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public class ApplicationUnitOfWork : UnitOfWork, IApplicationUnitOfWork
    {
        public IProductRepository ProductRepository { get; private set; }

        public ICategoryRepository CategoryRepository { get; private set; }
        public ISqlUtility SqlUtility { get; private set; }

        public ApplicationUnitOfWork(ApplicationDbContext context, IProductRepository productRepository, ICategoryRepository categoryRepository) : base(context) 
        {
            ProductRepository = productRepository;
            CategoryRepository = categoryRepository;
            SqlUtility = new SqlUtility(context.Database.GetDbConnection());
        }
    }
 }
