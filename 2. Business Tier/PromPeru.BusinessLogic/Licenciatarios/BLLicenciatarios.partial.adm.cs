using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;
using System.Data;
using System.IO;

namespace PromPeru.BusinessLogic
{
	public partial class BLLicenciatarios
	{
        #region [ Consultas ]
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item)
        {
            try
            {
                return this.Repository.GetListLicenciatarios_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }

        public Licenciatarios GetDashBoard_With_Filters(Licenciatarios item)
        {
            try
            {
                return this.Repository.GetDashBoard_With_Filters(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm(Licenciatarios item)
        {
            try
            {
                return this.Repository.GetListLicenciatariosAll_Adm(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public DataSet GetListLicenciatariosAll_Adm_ds(Licenciatarios request)
        {
            try
            {
                return this.Repository.GetListLicenciatariosAll_Adm_ds(request);
            }
            catch (Exception ex)
            { throw ex; }
        }

        public bool SaveLicenciatarioCargaArchivo(ref Licenciatarios item)
        {
            try
            {
                return this.Repository.SaveLicenciatarioCargaArchivo(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Licenciatarios GetDashBoard()
        {
            try
            {
                return this.Repository.GetDashBoard();
            }
            catch (Exception ex)
            { throw ex; }
        }
        public bool SaveLicenciatarioCargaArchivoAll(ref ObservableCollection<Licenciatarios> licenciatarios, ref Licenciatarios resumen)
        {
            try
            {
                int i;

                resumen.REGISTROS_LEIDOS = 0;
                resumen.REGISTROS_INGRESADOS = 0;
                resumen.REGISTROS_INVALIDOS = 0;
                resumen.REGISTROS_REPETIDOS = 0;

                using (TransactionScope tran = new TransactionScope())
                {
                    for (i = 0; i < licenciatarios.Count; ++i)
                    {
                        Licenciatarios liquidacion = licenciatarios[i];
                        this.Repository.SaveLicenciatarioCargaArchivo(ref liquidacion);
                        licenciatarios[i] = liquidacion;

                        if (liquidacion.INSERCION_OK == 1)
                        {
                            resumen.REGISTROS_INGRESADOS = resumen.REGISTROS_INGRESADOS + 1;
                        }
                        else
                        {
                            if (liquidacion.NRO_DOCUMENTO_INVALIDO == 1 || liquidacion.VIGENCIA_INVALIDO == 1 || liquidacion.RANGO_FECHA_INVALIDO == 1 || liquidacion.NRO_DOCUMENTO_VACIO == 1)
                            {
                                resumen.REGISTROS_INVALIDOS = resumen.REGISTROS_INVALIDOS + 1;
                            }
                            if (liquidacion.REPETIDO == 1)
                            {
                                resumen.REGISTROS_REPETIDOS = resumen.REGISTROS_REPETIDOS + 1;
                            }
                        }
                    }

                    resumen.REGISTROS_LEIDOS = i;

                    tran.Complete();
                }

                return true;
            }
            catch (Exception ex)
            { throw ex; }
        }

        private IEnumerable<string[]> leerLineaCSV(byte[] buffer, char[] separators)
        {
            string currentLine;

            using (var stream = new MemoryStream(buffer))
            {

                using (var reader = new StreamReader(stream, Encoding.Default, true, 1024))
                {
                    while ((currentLine = reader.ReadLine()) != null)
                    {
                        yield return currentLine.Split(separators, StringSplitOptions.None);
                    }
                }

            }
        }

        public ObservableCollection<Licenciatarios> GetAllLicenciatarios_Carga(byte[] archivo, string USUARIO, ref int Invalidos)
        {
            ObservableCollection<Licenciatarios> resultados = new ObservableCollection<Licenciatarios>();
            try
            {
                Func<string[], int, string, string> valueOrDefault = (string[] row, int index, string _default) => {
                    string ret_value = _default;
                    if (index < row.Length && !string.IsNullOrEmpty(row[index]))
                    {
                        ret_value = row[index];
                    }
                    return ret_value;
                };

                Func<string, char[], string> removeChars = (string value, char[] removables) => {
                    return string.Join("", value.Split(removables));
                };

                Func<string, int, int, string> trySubStr = (string value, int subs_start, int subs_len) => {
                    string ret_value = value;
                    if (subs_start < value.Length && (subs_start + subs_len - 1) < value.Length)
                    {
                        ret_value = value.Substring(subs_start, subs_len);
                    }
                    return ret_value;
                };


                bool primero = true;
                foreach (var linea in leerLineaCSV(archivo, new[] { ';' }))
                {
                    try
                    {
                        var primer = valueOrDefault(linea, 0, "");
                        string[] cabs = primer.Split(',');

                        if (primero)
                        {

                            primero = false;

                            if (cabs[0] != "NROLICENCIA")
                                break;
                            if (cabs[1] != "NRODOC")
                                break;
                            if (cabs[2] != "LICENCIATARIO")
                                break;
                            if (cabs[3] != "GIRO")
                                break;
                            if (cabs[4] != "EMAIL")
                                break;
                            if (cabs[5] != "WEB")
                                break;
                            if (cabs[6] != "DOMICILIO")
                                break;
                            if (cabs[7] != "PROVINCIA")
                                break;
                            if (cabs[8] != "DEPARTAMENTO")
                                break;
                            if (cabs[9] != "PAIS")
                                break;
                            if (cabs[10] != "NUMTEL")
                                break;
                            if (cabs[11] != "MARCASOLICITADA")
                                break;
                            if (cabs[12] != "TIPOUSO")
                                break;
                            //if (cabs[13] != "APLICAEN")
                            //    break;
                            if (cabs[13] != "AMBITO")
                                break;
                            if (cabs[14] != "VIGENCIA")
                                break;
                            if (cabs[15] != "LICENCIA")
                                break;
                            if (cabs[16] != "NROCOMITE")
                                break;
                            if (cabs[17] != "ANIO")
                                break;
                            if (cabs[18] != "CADUCADA")
                                break;
                            if (cabs[19] != "RENOVACION")
                                break;
                            continue;
                        }

                        //OBETENER ID POR DESCRICPION
                        var descGiro = Giros_Repository.GetOneGirosPorDescripcionLarga(cabs[3].ToUpper());
                        var descProvincia = Provincias_Repository.GetOneProvinciasPorDescripcionLarga(cabs[7].ToUpper());
                        var descDepartamento = Departamentos_Repository.GetOneDepartamentosPorDescripcionLarga(cabs[8].ToUpper());
                        var descPais = Paises_Repository.GetOnePaisesPorDescripcionLarga(cabs[9].ToUpper());
                        var descTipousos = Tipousos_Repository.GetOneTipousosPorDescripcionLarga(cabs[12].ToUpper());
                        var descAmbitos = Ambitos_Repository.GetOneAmbitosPorDescripcionLarga(cabs[14].ToUpper());


                        //OBETENER ID POR DESCRICPION

                        Licenciatarios licenciatario = new Licenciatarios();
                        licenciatario.NRO_LICENCIA = cabs[0].ToUpper();
                        licenciatario.NRO_DOCUMENTO = cabs[1].ToUpper();
                        licenciatario.NOMBRE_LICENCIATARIO = cabs[2].ToUpper();
                        licenciatario.ID_GIROS = descGiro == null?1: descGiro.ID_GIROS;
                        licenciatario.EMAIL = cabs[4].ToUpper();
                        licenciatario.PAGINA_WEB = cabs[5].ToUpper();
                        licenciatario.DOMICILIO = cabs[6].ToUpper();
                        licenciatario.ID_PROVINCIAS = descProvincia == null ? 1 : descProvincia.ID_PROVINCIAS;
                        licenciatario.ID_DEPARTAMENTOS = descDepartamento == null ? 1 : descDepartamento.ID_DEPARTAMENTOS;
                        licenciatario.ID_PAISES = descPais == null ? 1 : descPais.ID_PAISES;
                        licenciatario.NRO_TELEFONO1 = cabs[10].ToUpper();
                        licenciatario.MARCA_SOLICITADA = cabs[11].ToUpper();
                        licenciatario.ID_TIPOUSOS = descTipousos == null ? 1 : descTipousos.ID_TIPOUSOS;
                        //licenciatario.APLICAR_EN = cabs[13].ToUpper();
                        licenciatario.ID_AMBITOS = descAmbitos == null ? 1 : descAmbitos.ID_AMBITOS;
                        licenciatario.VIGENCIA = cabs[14].ToUpper();
                        licenciatario.LICENCIA = cabs[15].ToUpper();
                        licenciatario.NRO_COMITE = cabs[16].ToUpper();
                        licenciatario.ANIO = cabs[17].ToUpper();
                        licenciatario.ID_CADUCADAS = 1;
                        licenciatario.RENOVACION = true;


                        licenciatario.USUARIO = USUARIO;
                        resultados.Add(licenciatario);
                    }

                    catch (Exception)
                    {
                        Invalidos++;
                        continue;
                    }
                }
                Utils.custom_debug_obj(resultados);
                return resultados;
            }
            catch (Exception ex)
            {
                resultados = new ObservableCollection<Licenciatarios>();
                throw ex;
            }
        }

        #endregion

        #region [ Metodos ]

        #endregion
    }
}
