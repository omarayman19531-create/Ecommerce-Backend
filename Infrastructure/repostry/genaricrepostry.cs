using ecomerce.domain.entity;
using ecomerce.domain.interfac;

using ecomerce.infrsutractor.Data;
using ecomerce.infrsutractor.Expation;
using ecommerce.application.dto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ecomerce.infrsutractor.repostry
{
   public class genaricrepostry<Tentity>(AppDbContext context,IMemoryCache cache, IDistributedCache distributedCache) : iGenraic<Tentity> where Tentity :class
    {
        public async Task<Tentity> addasynac(Tentity entity)
        {
            context.Set<Tentity>().Add(entity);
            await context.SaveChangesAsync();
            cache.Remove($"all{typeof(Tentity).Name}");
            return entity;
             
        }

        public async Task<bool> dletaeasync(Guid id)
        {
            var result = await context.Set<Tentity>().FindAsync(id);

            if (result == null)
                throw new ItemNotFoundException($"Item with id {id} not found");
              context.Set<Tentity>().Remove(result);
            await context.SaveChangesAsync();
            cache.Remove($"all{typeof(Tentity).Name}");


            return true;

        }

        public async Task<IEnumerable<Tentity>> GetallAsync()
        {
            var cashname = $"all_{typeof(Tentity).Name}";
            string readcash = await distributedCache.GetStringAsync(cashname);
            if (string.IsNullOrEmpty(readcash))
            {
                var data = await context.Set<Tentity>().ToListAsync();
                var time = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),


                };
                var encrypt = JsonSerializer.Serialize(data);

                await distributedCache.SetStringAsync(cashname, encrypt, time);
                return data;

            }
            var result = JsonSerializer.Deserialize<List<Tentity>>(readcash);
            return result;

        }




            //string cashname = $"all{typeof(Tentity).Name}";
            //IEnumerable<Tentity> Data;
            //if(!cache.TryGetValue(cashname, out Data))
            //{
            //    var result= await context.Set<Tentity>().ToListAsync();
            //    var cashopation = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
            //    cache.Set(cashname, result,cashopation);
            //    Data = result;
            //}
            //return Data;
        

        public async Task<Tentity> GetByIdAsync(Guid id)
        {
            var result = await context.Set<Tentity>().FindAsync(id);
            if (result == null)
                new serviesresponce(false, "not found");
            return result;

        }

        public async Task<bool> updateasynac(Tentity tentity)
        {

            context.Set<Tentity>().Update(tentity);

            var result = await context.SaveChangesAsync();
            cache.Remove($"all{typeof(Tentity).Name}");

            return result > 0;



        }
    }
}
