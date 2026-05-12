pipeline {
    agent any
    environment {
        SOLUTION_PATH="MVCCore_WebAPIForJenkin.slnx"
        PROJECT_PATH="MVCCore_WebAPIForJenkin/MVCCore_WebAPIForJenkin.csproj"
        BUILD_CONFIG="Release"
        OUTPUT_DIR="public"
    }
    stages {
        stage("Restore") {
            steps {
                echo "Restoring Nuget Packages"
                bat "dotnet restore ${SOLUTION_PATH}"
            }
        }
        stage("Build") {
            steps {
                echo "Building the solution"
                bat "dotnet build ${SOLUTION_PATH} --configuration ${BUILD_CONFIG} --no-restore"
            }
        }
        stage("Test") {
            steps {
                echo "Running Unit Tests"
            }
        }
        stage("Publish") {
            steps {
                echo "Publishing API"
                bat "dotnet publish ${PROJECT_PATH} --configuration ${BUILD_CONFIG} --output ${OUTPUT_DIR} --no-build"
            }
        }
    }
    post {
        failure {
            echo "Build Failed."
        }

        success {
            echo "Pipeline Completed Successfully."
        }
    }
}