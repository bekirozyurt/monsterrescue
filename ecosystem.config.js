module.exports = { apps: [{ name:'monsterrescue', cwd:__dirname+'/Website', script:'server.mjs', instances:1, exec_mode:'fork', env:{NODE_ENV:'production',PORT:'3095',HOST:'127.0.0.1'} }] }
