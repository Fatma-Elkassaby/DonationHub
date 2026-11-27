using DonationHub.Application.Abstractions;
using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Exceptions;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DonationHubDbContext _context;

        public UnitOfWork(DonationHubDbContext context)
        {
            _context = context;
        }

        public async Task<int> CompleteAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ConcurrencyConflictException("The entity was modified by another request.",ex);
            }
        }
    }
}
