# Build the Docker image
docker build -t retirement-planner-api .

# Run the container
docker run -d -p 8080:8080 --name retirement-planner retirement-planner-api

# Stop the container
docker stop retirement-planner

# Remove the container
docker rm retirement-planner

# View logs
docker logs retirement-planner
