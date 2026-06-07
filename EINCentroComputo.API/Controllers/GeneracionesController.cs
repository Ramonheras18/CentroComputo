using Microsoft.AspNetCore.Mvc;
using EIN.Entidades;
using CentroComputo.DATA.DataContext;
using EIN.DTOS;
using AutoMapper;

namespace EINCentroComputo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneracionesController : ControllerBase
    {
        private readonly BaseContext _context;
        private readonly IMapper  _mapper;
        public  GeneracionesController(BaseContext conext, IMapper mapper )
        { _context = conext;
            _mapper = mapper;
        }
        [HttpGet]//obtener informacion select
        public IActionResult Get()
        {
            try
            {
                var generaciones = _context.Generaciones
                    .Where(X => X.EstaActivo==true)
                    .Select(X => _mapper.Map<GeneracionGetDTO>(X))
                    .ToList();
                if (generaciones == null || generaciones.Count == 0)
                    return NoContent();

                return Ok(generaciones);
            }
            catch (Exception ex) 
            { 
             return BadRequest(ex.Message);
            }




          
        }
        [HttpPost]//agregar informacion insert 
        public IActionResult post([FromBody] GeneracionSetDTO newObj)
        {

            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();
                var obj = _mapper.Map<GeneracionEntity>(newObj);

                _context.Generaciones.Add(obj);
                _context.SaveChanges();
                return CreatedAtAction(nameof(Get), newObj);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }








        }

        [HttpDelete("{id}")] // eliminar informacion delete
        public IActionResult delete(int id)
   
       {

            try
            {

                var generacion = _context.Generaciones.Find(id);
                if (generacion == null)
                    return NotFound();
               // _context.Generaciones.Remove(generacion);
                    generacion.EstaActivo = false;
                _context.Generaciones.Update(generacion);
                _context.SaveChanges();
                return Ok("Generacion eliminada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }





          
        }

        [HttpPut("{id}")] // actualizar informacion update
        public IActionResult put(int id, [FromBody] GeneracionSetDTO updatedObj)
        {


            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();
                var generacion = _context.Generaciones.Where(x => x.Id ==id && x.EstaActivo).FirstOrDefault(); ;
                {
                    generacion.Nombre = updatedObj.Nombre;
                    _context.Generaciones.Update(generacion);
                    _context.SaveChanges();
                    return Ok("Generacion actualizada correctamente");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }






        }

        [HttpPatch("{id}")] // actualizar informacion parcialmente update
        public IActionResult patch(int id, [FromBody] GeneracionEntity updatedObj)
        {
           return Ok("Generacion actualizada parcialmente correctamente");
        }
    }
}

