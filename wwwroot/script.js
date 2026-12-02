$(document).ready(function () {

    // Change this port if your API uses a different HTTPS port.
    const API_URL = "https://localhost:7251/api/Movie";

    // Load all movies when the page opens.
    loadMovies();

    // GET: Retrieve all movies.
    function loadMovies() {
        $("#listMessage").removeClass("success error").text("Loading movies...");

        $("#movieTableBody").html(
            '<tr><td colspan="6">Loading movies...</td></tr>'
        );

        $.ajax({
            url: `${API_URL}/GetAllMovies`,
            type: "GET",

            success: function (movies) {
                displayMovies(movies);
                $("#listMessage")
                    .removeClass("error")
                    .addClass("success")
                    .text(`${movies.length} movie(s) loaded.`);
            },

            error: function (xhr) {
                $("#movieTableBody").html(
                    '<tr><td colspan="6">Unable to load movies.</td></tr>'
                );

                showListMessage(
                    getErrorMessage(xhr, "Could not load movies. Check whether the API is running."),
                    "error"
                );
            }
        });
    }

    // Display movies in the HTML table.
    function displayMovies(movies) {
        const tbody = $("#movieTableBody");
        tbody.empty();

        if (!movies || movies.length === 0) {
            tbody.html(
                '<tr><td colspan="6">No movies found.</td></tr>'
            );
            return;
        }

        movies.forEach(function (movie) {
            const row = $("<tr></tr>");

            // Use .text() so movie data is treated as text, not HTML.
            row.append($("<td></td>").text(movie.id));
            row.append($("<td></td>").text(movie.name));
            row.append($("<td></td>").text(movie.description || ""));
            row.append($("<td></td>").text(movie.type));
            row.append($("<td></td>").text(movie.rating));

            const deleteButton = $("<button></button>")
                .addClass("btn btn-delete delete-btn")
                .attr("type", "button")
                .attr("data-id", movie.id)
                .text("Delete");

            const actionCell = $("<td></td>");
            actionCell.append(deleteButton);
            row.append(actionCell);

            tbody.append(row);
        });
    }

    // POST: Create a new movie.
    $("#movieForm").on("submit", function (event) {
        event.preventDefault();

        const rating = Number($("#rating").val());

        if (!Number.isInteger(rating) || rating < 0 || rating > 10) {
            showFormMessage("Rating must be a whole number between 0 and 10.", "error");
            return;
        }

        const movie = {
            name: $("#name").val().trim(),
            description: $("#description").val().trim(),
            type: $("#type").val().trim(),
            rating: rating
        };

        if (!movie.name || !movie.type) {
            showFormMessage("Movie name and type are required.", "error");
            return;
        }

        const submitButton = $("#movieForm button[type='submit']");
        submitButton.prop("disabled", true).text("Adding...");

        $.ajax({
            url: `${API_URL}/CreateMovie`,
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(movie),

            success: function (response) {
                showFormMessage(
                    typeof response === "string"
                        ? response
                        : "Movie created successfully.",
                    "success"
                );

                $("#movieForm")[0].reset();
                loadMovies();
            },

            error: function (xhr) {
                showFormMessage(
                    getErrorMessage(xhr, "Unable to create the movie."),
                    "error"
                );
            },

            complete: function () {
                submitButton.prop("disabled", false).text("Add Movie");
            }
        });
    });

    // GET: Retrieve movies above the selected rating.
    $("#filterBtn").on("click", function () {
        const ratingText = $("#minRating").val();
        const rating = Number(ratingText);

        if (
            ratingText === "" ||
            !Number.isInteger(rating) ||
            rating < 0 ||
            rating > 10
        ) {
            showListMessage("Enter a whole-number rating from 0 to 10.", "error");
            return;
        }

        $("#listMessage").removeClass("success error").text("Filtering movies...");

        $.ajax({
            url: `${API_URL}/GetMoviesAboveRating/${rating}`,
            type: "GET",

            success: function (movies) {
                displayMovies(movies);

                showListMessage(
                    `${movies.length} movie(s) rated above ${rating}.`,
                    "success"
                );
            },

            error: function (xhr) {
                showListMessage(
                    getErrorMessage(xhr, "Unable to filter movies."),
                    "error"
                );
            }
        });
    });

    // Show all movies again.
    $("#showAllBtn, #refreshBtn").on("click", function () {
        loadMovies();
    });

    // DELETE: Remove a movie by its ID.
    // Event delegation allows this to work for dynamically created rows.
    $("#movieTableBody").on("click", ".delete-btn", function () {
        const movieId = $(this).attr("data-id");

        if (!confirm(`Are you sure you want to delete movie ID ${movieId}?`)) {
            return;
        }

        const button = $(this);
        button.prop("disabled", true).text("Deleting...");

        $.ajax({
            url: `${API_URL}/DeleteMovie/${movieId}`,
            type: "DELETE",

            success: function () {
                // The API returns HTTP 204 No Content after deletion.
                loadMovies();
            },

            error: function (xhr) {
                button.prop("disabled", false).text("Delete");

                showListMessage(
                    getErrorMessage(xhr, "Unable to delete the movie."),
                    "error"
                );
            }
        });
    });

    function showFormMessage(message, type) {
        $("#formMessage")
            .removeClass("success error")
            .addClass(type)
            .text(message);
    }

    function showListMessage(message, type) {
        $("#listMessage")
            .removeClass("success error")
            .addClass(type)
            .text(message);
    }

    function getErrorMessage(xhr, fallback) {
        if (xhr.responseJSON) {
            const data = xhr.responseJSON;

            if (typeof data === "string") {
                return data;
            }

            if (data.title) {
                return data.title;
            }

            if (data.message) {
                return data.message;
            }

            if (data.errors) {
                return Object.values(data.errors).flat().join(" ");
            }
        }

        if (xhr.responseText && xhr.responseText.length < 300) {
            return xhr.responseText;
        }

        return fallback;
    }
});