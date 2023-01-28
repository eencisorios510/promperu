using System;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity;
using PromPeru.Entities;
using PromPeru.DataAccess;

namespace PromPeru.BusinessLogic
{
	public partial class BLLicenciatarios : IBLLicenciatarios
	{
		#region [ Propiedades ]

		public IUnityContainer ContainerService { get; set; }

		[Dependency]
		public IDALicenciatarios Repository { get; set; }
        public IDAGiros Giros_Repository { get; set; }
        public IDAProvincias Provincias_Repository { get; set; }
        public IDADepartamentos Departamentos_Repository { get; set; }
        public IDAPaises Paises_Repository { get; set; }
        public IDATipousos Tipousos_Repository { get; set; }
        public IDAAmbitos Ambitos_Repository { get; set; }
        #endregion

        #region [ Constructores ]

        public BLLicenciatarios(IDALicenciatarios x_container

            , IDAGiros a_container
               , IDAProvincias b_container
               , IDADepartamentos c_container
               , IDAPaises d_container
               , IDATipousos e_container
               , IDAAmbitos f_container

            )
		{
			Repository = x_container;
            Giros_Repository = a_container;
            Provincias_Repository = b_container;
            Departamentos_Repository = c_container;
            Paises_Repository = d_container;
            Tipousos_Repository = e_container;
            Ambitos_Repository = f_container;
        }

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Licenciatarios> GetAll()
		{
			try
			{
				return this.Repository.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Licenciatarios GetOne(Int32 ID_LICENCIATARIOS)
		{
			try
			{
				return this.Repository.GetOne(ID_LICENCIATARIOS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion

		#region [ Metodos ]

		public bool Save(ref Licenciatarios item)
		{
			try
			{
				return this.Repository.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool Delete(ref Licenciatarios item)
		{
			try
			{
				return this.Repository.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool Save(ref ObservableCollection<Licenciatarios> items)
		{
			try
			{
				for (int i = 0; i < items.Count; ++i)
				{
					var item = items.ElementAt(i);
					this.Repository.Save(ref item);
				}
				return true;
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}
