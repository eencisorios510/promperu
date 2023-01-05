using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLIdiomas
	{
        #region [ Consultas ]
        public ObservableCollection<Idiomas> GetListIdiomas_Adm(ref Idiomas item)
        {
            try
            {
                return this.Repository.GetListIdiomas_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Idiomas GetOneIdiomaPorDescripcionCorta(string DESCRIPCION_CORTO)
        {
            try
            {
                return this.Repository.GetOneIdiomaPorDescripcionCorta(DESCRIPCION_CORTO);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Idiomas GetOneIdiomaPorDescripcionLarga(string DESCRIPCION_LARGO)
        {
            try
            {
                return this.Repository.GetOneIdiomaPorDescripcionLarga(DESCRIPCION_LARGO);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}
