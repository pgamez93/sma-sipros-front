using System;
using AutoMapper;
using System.Linq;
using System.Data;
using DataAccessObject;
using System.Data.Entity;
using System.Transactions;
using System.Linq.Expressions;
using System.Collections.Generic;
using EntityFramework.BulkInsert.Extensions;

namespace DataAccessLayer
{
    public class GenericRepository<TEntity, TDto> where TEntity : class
    {
        internal SiprosEntities context = new SiprosEntities();
        internal DbSet<TEntity> dbSet;

        public GenericRepository()
        {
            this.dbSet = context.Set<TEntity>();
        }

        public IEnumerable<TDto> Get(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = "")
        {

            IQueryable<TEntity> query = dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                var obj = orderBy(query).ToList();

                Mapper.Initialize(cfg =>
                {
                    cfg.CreateMissingTypeMaps = true;
                    cfg.CreateMap<TEntity, TDto>().ReverseMap();
                });

                var Salida = AutoMapper.Mapper.Map<List<TDto>>(obj);

                return Salida;
            }
            else
            {
                List<TEntity> obj = query.ToList();
                Mapper.Initialize(cfg =>
                {
                    cfg.CreateMissingTypeMaps = true;
                    cfg.CreateMap<TEntity, TDto>().ReverseMap();
                });

                var Salida = AutoMapper.Mapper.Map<List<TDto>>(obj);

                return Salida;
            }
        }

        public TDto GetById(object id)
        {
            TEntity obj = dbSet.Find(id);

            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TEntity, TDto>().ReverseMap();
            });

            var Salida = AutoMapper.Mapper.Map<TDto>(obj);

            return Salida;
        }

        public void Insert(TDto Dto)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TDto, TEntity>().ReverseMap();
            });
            var Entrada = AutoMapper.Mapper.Map<TEntity>(Dto);
            dbSet.Add(Entrada);
            context.Entry(Entrada).State = EntityState.Added;
            Save();
        }

        private void Delete(object id)
        {
            TEntity entityToDelete = dbSet.Find(id);
            Delete(entityToDelete);

        }

        private void Delete(TEntity entityToDelete)
        {
            if (context.Entry(entityToDelete).State == EntityState.Detached)
            {
                dbSet.Attach(entityToDelete);
            }
            dbSet.Remove(entityToDelete);
            context.Entry(entityToDelete).State = EntityState.Deleted;
            Save();
        }

        public void Update(TDto Dto, int Key)
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMissingTypeMaps = true;
                cfg.CreateMap<TDto, TEntity>().ReverseMap();
            });
            using (context)
            {
                TEntity obj = dbSet.Find(Key);
                AutoMapper.Mapper.Map(Dto, obj, Dto.GetType(), obj.GetType());
                context.Entry(obj).State = EntityState.Modified;
                dbSet.Attach(obj);
                Save();
            }
        }

        public int BulkCopy(List<TDto> listDTO)
        {
            using (var ctx = context)
            {
                Mapper.Initialize(cfg =>
                {
                    cfg.CreateMissingTypeMaps = true;
                    cfg.CreateMap<TDto, TEntity>().ReverseMap();
                });

                var SalidaMAP = AutoMapper.Mapper.Map<List<TEntity>>(listDTO);

                using (TransactionScope transactionScope = new TransactionScope())
                {
                    ctx.BulkInsert(SalidaMAP);
                    ctx.SaveChanges();
                    transactionScope.Complete();
                }
                return 1;
            }
        }

        private void Save()
        {
            context.SaveChanges();
        }

        public virtual void Dispose()
        {
            context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
