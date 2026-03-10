using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ZapatillasExamen.Data;
using ZapatillasExamen.Models;

namespace ZapatillasExamen.Repositories
{
    #region PROCEDURES
    //CREATE PROCEDURE SP_IMAGENES_ZAPATILLAS
    //(@IDPRODUCTO INT, @POSICION INT)
    //AS
    //    SELECT IDIMAGEN, IDPRODUCTO, IMAGEN FROM
    //        (SELECT CAST(
    //            ROW_NUMBER() OVER(ORDER BY IDIMAGEN) AS INT) 
    //   AS POSICION,
    //            IDIMAGEN, IDPRODUCTO, IMAGEN

    //        FROM IMAGENESZAPASPRACTICA

    //        WHERE IDPRODUCTO = @IDPRODUCTO) AS QUERY

    //    WHERE QUERY.POSICION = @POSICION
    //GO
    #endregion

    public class RepositoryZapatillas
    {
        private ZapatillasContext context;

        public RepositoryZapatillas(ZapatillasContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task<int> GetNumeroImagenesAsync(int idzapatilla)
        {
            return await this.context.ImagenesZapatillas.Where(z => z.IdProducto == idzapatilla).CountAsync();
        }

        public async Task<Zapatilla> FindZapatillaAsync(int idzapatilla)
        {
            return await this.context.Zapatillas.FindAsync(idzapatilla);
        }

        public async Task<ImagenZapatilla> GetImagenByPosicionAsync(int posicion, int idzapatilla)
        {
            string sql = "SP_IMAGENES_ZAPATILLAS @IDPRODUCTO, @POSICION";
            SqlParameter pamIdZapatilla = new SqlParameter("@IDPRODUCTO", idzapatilla);
            SqlParameter pamPosicion = new SqlParameter("@POSICION", posicion);

            var consulta = await this.context.ImagenesZapatillas.FromSqlRaw(sql, pamIdZapatilla, pamPosicion).ToListAsync();

            ImagenZapatilla imagen = consulta.FirstOrDefault();

            return imagen;
        }

        public async Task<int> GetNumRegistrosByZapatatillaAsync(int posicion, int idzapatilla)
        {
            return await this.context.ImagenesZapatillas.Where(z => z.IdProducto == idzapatilla).CountAsync();
        }
    }
}