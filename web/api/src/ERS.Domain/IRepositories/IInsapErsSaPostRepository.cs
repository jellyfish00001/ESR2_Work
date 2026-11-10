using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IInsapErsSaPostRepository : IRepository<InsapErsSaPost, Guid>
    {
        Task<List<InsapErsSaPost>> GetAllList();
        Task<bool> IsSAdetailAllSucess(string rno, string refno);
        Task<bool> IsSAdetailAllSucessByRno(string rno);
        Task<List<InsapErsSaPost>> GetInsapErsSaPostByRnoAndRef(string rno, string refno);

    }
}

