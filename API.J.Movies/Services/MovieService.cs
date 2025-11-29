using API.J.Movies.DAL.Dtos.Movie;
using API.J.Movies.DAL.Models;
using API.J.Movies.Repository.IRepository;
using API.J.Movies.Services.IServices;
using AutoMapper;
using System.Collections;

namespace API.J.Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _MovieRepository;
        private readonly IMapper _mapper;

        public MovieService(IMovieRepository MovieRepository, IMapper mapper)
        {
            _MovieRepository = MovieRepository;
            _mapper = mapper;
        }

        public Task<bool> MovieExistsByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> MovieExistsByNameAsync(string name)
        {
            throw new NotImplementedException();
        }

        public async Task<MovieDto> CreateMovieAsync(MovieCreateUpdateDto MovieCreateDto)
        {
            //Validar si la pelicula ya existe
            var MovieExists = await _MovieRepository.MovieExistsByNameAsync(MovieCreateDto.Name);

            if (MovieExists)
            {
                throw new InvalidOperationException($"Ya existe una pelicula con el nombre de '{MovieCreateDto.Name}'");
            }

            //Mapear el DTO a la entidad
            var Movie = _mapper.Map<Movie>(MovieCreateDto);

            //Crear la pelicula en el repositorio
            var MovieCreated = await _MovieRepository.CreateMovieAsync(Movie);

            if (!MovieCreated)
            {
                throw new Exception("Ocurrió un error al crear la pelicula.");
            }

            //Mapear la entidad creada a DTO
            return _mapper.Map<MovieDto>(Movie);
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            await GetMovieByIdAsync(id);

            var isDeleted = await _MovieRepository.DeleteMovieAsync(id);

            if (!isDeleted)
            {
                throw new Exception("Ocurrió un error al eliminar la pelicula.");
            }

            return isDeleted;
        }

        public async Task<ICollection<MovieDto>> GetMoviesAsync()
        {
            // Obtener las peliculas del repositorio
            var Movies = await _MovieRepository.GetMoviesAsync();

            // Mapear toda la colección de una vez
            return _mapper.Map<ICollection<MovieDto>>(Movies);
        }

        public async Task<MovieDto> GetMovieAsync(int id)
        {
            // Obtener la pelicula del repositorio
            var Movie = await GetMovieByIdAsync(id);

            // Mapear toda la colección de una vez
            return _mapper.Map<MovieDto>(Movie);
        }

        public async Task<MovieDto> UpdateMovieAsync(MovieCreateUpdateDto dto, int id)
        {
            //Verificar si la pelicula existe
            var existingMovie = await GetMovieByIdAsync(id);

            var nameExists = await _MovieRepository.MovieExistsByNameAsync(dto.Name);
            if (nameExists)
            {
                throw new InvalidOperationException($"Ya existe una pelicula con el nombre de '{dto.Name}'");
            }

            //Mapear los cambios del DTO a la entidad existente Movie
            _mapper.Map(dto, existingMovie);

            //Actualizar la pelicula en el repositorio
            var isUpdated = await _MovieRepository.UpdateMovieAsync(existingMovie);

            if (!isUpdated)
            {
                throw new Exception("Ocurrió un error al actualizar la pelicula.");
            }

            //retornar el MovieDto actualizado
            return _mapper.Map<MovieDto>(existingMovie);
        }

        private async Task<Movie> GetMovieByIdAsync(int id)
        {
            var Movie = await _MovieRepository.GetMovieAsync(id);

            if (Movie == null)
            {
                throw new InvalidOperationException($"No se encontró la pelicula con ID: '{id}'");
            }

            return Movie;
        }
    }
}
